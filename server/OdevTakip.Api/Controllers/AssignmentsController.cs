using System.Linq.Expressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OdevTakip.Api.Contracts;
using OdevTakip.Api.Data;
using OdevTakip.Api.Email;
using OdevTakip.Api.Infrastructure;

namespace OdevTakip.Api.Controllers;

[ApiController]
[Authorize]
[Route("api")]
public class AssignmentsController(
    AppDbContext db,
    FileStorage storage,
    AssignmentNotifier notifier,
    ReminderOptions reminderOptions) : ControllerBase
{
    /// <summary>Ödevi, bakan kullanıcıya göre (öğretmen/öğrenci) özet bilgiye çevirir.</summary>
    private static Expression<Func<Assignment, AssignmentItem>> Project(string userId) => a =>
        new AssignmentItem(
            a.Id,
            a.ClassroomId,
            a.Classroom.Name,
            a.Title,
            a.Description,
            a.DueAt,
            a.CreatedAt,
            a.AttachmentFileName,
            a.Classroom.TeacherId == userId,
            a.Submissions.Where(s => s.StudentId == userId).Select(s => (DateTime?)s.SubmittedAt).FirstOrDefault(),
            a.Submissions.Where(s => s.StudentId == userId).Select(s => s.Grade).FirstOrDefault(),
            a.Classroom.TeacherId == userId
                ? a.Submissions.Count(s => a.Classroom.Members.Any(m => m.StudentId == s.StudentId))
                : null,
            a.Classroom.TeacherId == userId ? a.Classroom.Members.Count : null);

    /// <summary>Bir sınıfın ödevleri (sınıfın öğretmeni ve üyeleri görebilir).</summary>
    [HttpGet("classes/{classId:int}/assignments")]
    public async Task<ActionResult<List<AssignmentItem>>> ListForClass(int classId)
    {
        var userId = User.GetUserId();
        var hasAccess = await db.Classrooms.AnyAsync(c => c.Id == classId &&
            (c.TeacherId == userId || c.Members.Any(m => m.StudentId == userId)));
        if (!hasAccess) return NotFound();

        var items = await db.Assignments
            .Where(a => a.ClassroomId == classId)
            .OrderBy(a => a.DueAt)
            .Select(Project(userId))
            .ToListAsync();
        return Ok(items);
    }

    /// <summary>Panel için: kullanıcının tüm sınıflarındaki ödevler (son 7 gün içinde süresi dolanlar dahil).</summary>
    [HttpGet("assignments/upcoming")]
    public async Task<ActionResult<List<AssignmentItem>>> Upcoming()
    {
        var userId = User.GetUserId();
        var since = DateTime.UtcNow.AddDays(-7);

        var query = User.IsInRole(Roles.Teacher)
            ? db.Assignments.Where(a => a.Classroom.TeacherId == userId)
            : db.Assignments.Where(a => a.Classroom.Members.Any(m => m.StudentId == userId));

        var items = await query
            .Where(a => a.DueAt >= since)
            .OrderBy(a => a.DueAt)
            .Take(20)
            .Select(Project(userId))
            .ToListAsync();
        return Ok(items);
    }

    [HttpPost("classes/{classId:int}/assignments")]
    [Authorize(Roles = Roles.Teacher)]
    [RequestSizeLimit(FileStorage.MaxBytes + 1024 * 1024)]
    public async Task<ActionResult<AssignmentItem>> Create(int classId, [FromForm] CreateAssignmentForm form)
    {
        var userId = User.GetUserId();
        var classroom = await db.Classrooms.FirstOrDefaultAsync(c => c.Id == classId && c.TeacherId == userId);
        if (classroom is null) return NotFound();

        var dueAt = form.DueAt!.Value.UtcDateTime;
        if (dueAt <= DateTime.UtcNow)
            ModelState.AddModelError(nameof(form.DueAt), "Son teslim tarihi ileri bir tarih olmalı.");
        if (dueAt > DateTime.UtcNow.AddYears(2))
            ModelState.AddModelError(nameof(form.DueAt), "Son teslim tarihi en fazla 2 yıl sonrası olabilir.");
        if (form.File is not null && FileStorage.Validate(form.File) is { } fileError)
            ModelState.AddModelError(nameof(form.File), fileError);
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var assignment = new Assignment
        {
            ClassroomId = classId,
            Title = form.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(form.Description) ? null : form.Description.Trim(),
            DueAt = dueAt,
        };

        if (form.File is not null)
        {
            assignment.AttachmentStoredName = await storage.SaveAsync(form.File, HttpContext.RequestAborted);
            assignment.AttachmentFileName = FileStorage.SafeDisplayName(form.File.FileName);
        }

        // Son tarihi zaten hatırlatma penceresi içindeyse ayrıca hatırlatma gönderme:
        // "yeni ödev" e-postası son tarihi içeriyor.
        if (dueAt <= DateTime.UtcNow.AddHours(reminderOptions.WindowHours))
            assignment.ReminderSentAt = DateTime.UtcNow;

        db.Assignments.Add(assignment);
        await db.SaveChangesAsync();

        await notifier.NotifyNewAssignmentAsync(assignment.Id, HttpContext.RequestAborted);

        var item = await db.Assignments.Where(a => a.Id == assignment.Id).Select(Project(userId)).FirstAsync();
        return CreatedAtAction(nameof(Get), new { id = assignment.Id }, item);
    }

    [HttpGet("assignments/{id:int}")]
    public async Task<ActionResult<AssignmentItem>> Get(int id)
    {
        var userId = User.GetUserId();
        var item = await Accessible(id, userId).Select(Project(userId)).FirstOrDefaultAsync();
        return item is null ? NotFound() : Ok(item);
    }

    [HttpGet("assignments/{id:int}/attachment")]
    public async Task<IActionResult> DownloadAttachment(int id)
    {
        var a = await Accessible(id, User.GetUserId())
            .Select(a => new { a.AttachmentStoredName, a.AttachmentFileName })
            .FirstOrDefaultAsync();
        if (a?.AttachmentStoredName is null) return NotFound();

        return this.SendStoredFile(storage, a.AttachmentStoredName, a.AttachmentFileName!);
    }

    [HttpDelete("assignments/{id:int}")]
    [Authorize(Roles = Roles.Teacher)]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = User.GetUserId();
        var assignment = await db.Assignments
            .Include(a => a.Submissions)
            .FirstOrDefaultAsync(a => a.Id == id && a.Classroom.TeacherId == userId);
        if (assignment is null) return NotFound();

        var files = assignment.Submissions.Select(s => s.StoredName).Append(assignment.AttachmentStoredName).ToList();
        db.Assignments.Remove(assignment);
        await db.SaveChangesAsync();
        foreach (var f in files) storage.Delete(f);
        return NoContent();
    }

    /// <summary>Kullanıcının sınıfın öğretmeni ya da üyesi olduğu ödev.</summary>
    private IQueryable<Assignment> Accessible(int id, string userId) =>
        db.Assignments.Where(a => a.Id == id &&
            (a.Classroom.TeacherId == userId || a.Classroom.Members.Any(m => m.StudentId == userId)));
}
