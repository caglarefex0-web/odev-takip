using Microsoft.EntityFrameworkCore;
using OdevTakip.Api.Data;

namespace OdevTakip.Api.Email;

/// <summary>Ödevle ilgili bildirim e-postalarını hazırlayıp kuyruğa atar.</summary>
public class AssignmentNotifier(AppDbContext db, EmailQueue queue, EmailTemplates templates)
{
    /// <summary>Yeni ödev verildiğinde sınıftaki tüm öğrencilere e-posta.</summary>
    public async Task NotifyNewAssignmentAsync(int assignmentId, CancellationToken ct = default)
    {
        var a = await db.Assignments
            .Where(x => x.Id == assignmentId)
            .Select(x => new
            {
                Info = new EmailTemplates.AssignmentInfo(x.Id, x.Title, x.Classroom.Name, x.Classroom.Teacher.FullName, x.DueAt),
                Students = x.Classroom.Members.Select(m => new { m.Student.Email, m.Student.FullName }).ToList(),
            })
            .FirstOrDefaultAsync(ct);
        if (a is null) return;

        // Her öğrenciye ayrı e-posta: kimse diğer öğrencilerin adresini görmez.
        foreach (var s in a.Students.Where(s => !string.IsNullOrEmpty(s.Email)))
            queue.Enqueue(templates.NewAssignment(s.Email!, s.FullName, a.Info));
    }
}
