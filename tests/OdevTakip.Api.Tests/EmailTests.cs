using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using OdevTakip.Api.Data;
using OdevTakip.Api.Email;

namespace OdevTakip.Api.Tests;

public class EmailTests
{
    [Fact]
    public async Task Yeni_odev_verilince_siniftaki_her_ogrenciye_eposta_gider()
    {
        using var app = new TestApp();
        var teacher = await app.RegisterAsync("ogretmen@test.local", "Teacher", "Ayşe Yılmaz");
        var s1 = await app.RegisterAsync("ogrenci1@test.local", "Student");
        var s2 = await app.RegisterAsync("ogrenci2@test.local", "Student");
        var (classId, code) = await teacher.CreateClassAsync();
        await s1.JoinAsync(code);
        await s2.JoinAsync(code);

        await teacher.CreateAssignmentAsync(classId, "Türev <tekrarı>");
        await app.WaitForEmailsAsync(2);

        var sent = app.Emails.Sent.ToList();
        Assert.Equal(2, sent.Count);
        Assert.Equal(["ogrenci1@test.local", "ogrenci2@test.local"], sent.Select(e => e.To).Order());
        Assert.All(sent, e => Assert.Contains("Yeni ödev", e.Subject));
        // Kullanıcı girdisi HTML'e kodlanarak yazılır
        Assert.All(sent, e => Assert.Contains("Türev &lt;tekrarı&gt;", e.HtmlBody));
    }

    [Fact]
    public async Task Son_tarih_hatirlatmasi_yalnizca_teslim_etmeyenlere_bir_kez_gider()
    {
        using var app = new TestApp();
        var teacher = await app.RegisterAsync("ogretmen@test.local", "Teacher");
        var s1 = await app.RegisterAsync("ogrenci1@test.local", "Student");
        var s2 = await app.RegisterAsync("ogrenci2@test.local", "Student");
        var (classId, code) = await teacher.CreateClassAsync();
        await s1.JoinAsync(code);
        await s2.JoinAsync(code);

        var id = await teacher.CreateAssignmentAsync(classId, "Rapor", TimeSpan.FromDays(3));
        await s1.SubmitAsync(id);
        await app.WaitForEmailsAsync(2);
        while (app.Emails.Sent.TryDequeue(out _)) { } // "yeni ödev" e-postalarını temizle

        // Son tarihi 10 saat sonraya çek (24 saatlik pencereye girsin)
        await app.ServiceAsync(sp => sp.GetRequiredService<AppDbContext>().Assignments
            .Where(a => a.Id == id)
            .ExecuteUpdateAsync(u => u.SetProperty(a => a.DueAt, DateTime.UtcNow.AddHours(10))));

        var reminder = app.Services.GetServices<IHostedService>().OfType<DueReminderService>().Single();

        Assert.Equal(1, await reminder.RunOnceAsync(CancellationToken.None));
        await app.WaitForEmailsAsync(1);
        var mail = Assert.Single(app.Emails.Sent);
        Assert.Equal("ogrenci2@test.local", mail.To);
        Assert.Contains("Hatırlatma", mail.Subject);

        // İkinci turda tekrar gönderilmez
        Assert.Equal(0, await reminder.RunOnceAsync(CancellationToken.None));
    }
}
