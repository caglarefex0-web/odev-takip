using Microsoft.EntityFrameworkCore;
using OdevTakip.Api.Data;

namespace OdevTakip.Api.Email;

public class ReminderOptions
{
    /// <summary>Son tarihe kaç saat kala hatırlatılsın.</summary>
    public int WindowHours { get; set; } = 24;

    /// <summary>Kontrol sıklığı (saniye). Varsayılan: saat başı.</summary>
    public int CheckIntervalSeconds { get; set; } = 3600;
}

/// <summary>
/// Düzenli aralıklarla, son tarihine 24 saatten az kalmış ve hatırlatması henüz gitmemiş ödevleri bulur;
/// teslim etmemiş öğrencilere hatırlatma e-postası kuyruğa atar.
/// </summary>
public class DueReminderService(
    IServiceScopeFactory scopeFactory,
    ReminderOptions options,
    ILogger<DueReminderService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Uygulama açılırken migration'ların bitmesi için kısa bekle.
        await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);

        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(Math.Max(10, options.CheckIntervalSeconds)));
        do
        {
            try
            {
                var sent = await RunOnceAsync(stoppingToken);
                if (sent > 0) logger.LogInformation("Son tarih hatırlatması: {Count} e-posta kuyruğa alındı.", sent);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Son tarih hatırlatmaları kontrol edilirken hata oluştu.");
            }
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    /// <summary>Bir kontrol turu; kuyruğa alınan e-posta sayısını döner.</summary>
    public async Task<int> RunOnceAsync(CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var queue = scope.ServiceProvider.GetRequiredService<EmailQueue>();
        var templates = scope.ServiceProvider.GetRequiredService<EmailTemplates>();

        var now = DateTime.UtcNow;
        var until = now.AddHours(options.WindowHours);

        var due = db.Assignments.Where(a => a.ReminderSentAt == null && a.DueAt > now && a.DueAt <= until);
        var ids = await due.Select(a => a.Id).ToListAsync(ct);
        if (ids.Count == 0) return 0;

        // SQLite iç içe koleksiyon sorgusunu (APPLY) desteklemediği için düz satırlar halinde çek:
        // her satır = (ödev, henüz teslim etmemiş bir öğrenci).
        var rows = await (
                from a in due
                from m in a.Classroom.Members
                where !a.Submissions.Any(s => s.StudentId == m.StudentId)
                select new
                {
                    a.Id,
                    a.Title,
                    ClassName = a.Classroom.Name,
                    TeacherName = a.Classroom.Teacher.FullName,
                    a.DueAt,
                    m.Student.Email,
                    m.Student.FullName,
                })
            .ToListAsync(ct);

        var count = 0;
        foreach (var r in rows.Where(r => !string.IsNullOrEmpty(r.Email)))
        {
            var info = new EmailTemplates.AssignmentInfo(r.Id, r.Title, r.ClassName, r.TeacherName, r.DueAt);
            queue.Enqueue(templates.DueReminder(r.Email!, r.FullName, info, options.WindowHours));
            count++;
        }

        // Herkes teslim etmiş olsa bile ödevi "hatırlatıldı" olarak işaretle ki tekrar kontrol edilmesin.
        {
            await db.Assignments
                .Where(a => ids.Contains(a.Id))
                .ExecuteUpdateAsync(u => u.SetProperty(a => a.ReminderSentAt, now), ct);
        }

        return count;
    }
}
