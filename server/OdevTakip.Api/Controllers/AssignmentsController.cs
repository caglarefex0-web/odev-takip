using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using OdevTakip.Api.Contracts;
using OdevTakip.Api.Data;
using OdevTakip.Api.Infrastructure;

namespace OdevTakip.Api.Controllers;

[ApiController]
[Authorize]
[Route("api")]
public class AssignmentsController(AppDbContext db, FileStorage storage) : ControllerBase
{
    private static readonly FileExtensionContentTypeProvider ContentTypes = new();

    /// <summary>Bir sınıfın ödevleri (sınıfın öğretmeni ve üyeleri görebilir).</summary>
    [HttpGet("classes/{classId:int}/assignments")]
    public async Task<ActionResult<List<AssignmentItem>>> ListForClass(int classId)
    {
        var userId = User.GetUserId();
        var classroom = await db.Classrooms
            .Where(c => c.Id == classId)
            .Select(c => new { c.TeacherId, IsMember = c.Members.Any(m => m.StudentId == userId) })
            .FirstOrDefaultAsync();
        if (classroom is null || (classroom.TeacherId != userId && !classroom.IsMember)) return NotFound();

        var isOwner = classroom.TeacherId == userId;
        var items = await db.Assignments
            .Where(a => a.ClassroomId == classId)
            .OrderBy(a => a.DueAt)
            .Select(a => new AssignmentItem(a.Id, a.ClassroomId, a.Classroom.Name, a.Title, a.Description,
                a.DueAt, a.CreatedAt, a.AttachmentFileName, isOwner))
            .ToListAsync();
        return Ok(items);
    }

    /// <summary>Panel için: kullanıcının tüm sınıflarındaki ödevler (son 7 gün içinde süresi dolanlar dahil).</summary>
    [HttpGet("assignments/upcoming")]
    public async Task<ActionResult<List<AssignmentItem>>> Upcoming()
    {
        var userId = User.GetUserId();
        var isTeacher = User.IsInRole(Roles.Teacher);
        var since = DateTime.UtcNow.AddDays(-7);

        var query = isTeacher
            ? db.Assignments.Where(a => a.Classroom.TeacherId == userId)
            : db.Assignments.Where(a => a.Classroom.Members.Any(m => m.StudentId == userId));

        var items = await query
            .Where(a => a.DueAt >= since)
            .OrderBy(a => a.DueAt)
            .Take(20)
            .Select(a => new AssignmentItem(a.Id, a.ClassroomId, a.Classroom.Name, a.Title, a.Description,
                a.DueAt, a.CreatedAt, a.AttachmentFileName, isTeacher))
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

        db.Assignments.Add(assignment);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = assignment.Id }, new AssignmentItem(
            assignment.Id, classId, classroom.Name, assignment.Title, assignment.Description,
            assignment.DueAt, assignment.CreatedAt, assignment.AttachmentFileName, true));
    }

    [HttpGet("assignments/{id:int}")]
    public async Task<ActionResult<AssignmentItem>> Get(int id)
    {
        var (assignment, isOwner) = await FindAccessible(id);
        if (assignment is null) return NotFound();

        return Ok(new AssignmentItem(assignment.Id, assignment.ClassroomId, assignment.Classroom.Name,
            assignment.Title, assignment.Description, assignment.DueAt, assignment.CreatedAt,
            assignment.AttachmentFileName, isOwner));
    }

    [HttpGet("assignments/{id:int}/attachment")]
    public async Task<IActionResult> DownloadAttachment(int id)
    {
        var (assignment, _) = await FindAccessible(id);
        if (assignment?.AttachmentStoredName is null) return NotFound();

        var path = storage.GetPath(assignment.AttachmentStoredName);
        if (path is null) return NotFound();

        if (!ContentTypes.TryGetContentType(path, out var contentType))
            contentType = "application/octet-stream";
        // Dosya yetkiye bağlı; tarayıcı önbelleğinde kalıp aynı bilgisayardaki başka kullanıcıya sunulmasın.
        Response.Headers.CacheControl = "private, no-store";
        return PhysicalFile(path, contentType, assignment.AttachmentFileName);
    }

    [HttpDelete("assignments/{id:int}")]
    [Authorize(Roles = Roles.Teacher)]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = User.GetUserId();
        var assignment = await db.Assignments.FirstOrDefaultAsync(a => a.Id == id && a.Classroom.TeacherId == userId);
        if (assignment is null) return NotFound();

        db.Assignments.Remove(assignment);
        await db.SaveChangesAsync();
        storage.Delete(assignment.AttachmentStoredName);
        return NoContent();
    }

    /// <summary>Ödevi, kullanıcı sınıfın öğretmeni ya da üyesiyse döndürür; aksi halde null.</summary>
    private async Task<(Assignment? Assignment, bool IsOwner)> FindAccessible(int id)
    {
        var userId = User.GetUserId();
        var assignment = await db.Assignments
            .Include(a => a.Classroom)
            .FirstOrDefaultAsync(a => a.Id == id &&
                (a.Classroom.TeacherId == userId || a.Classroom.Members.Any(m => m.StudentId == userId)));
        return (assignment, assignment is not null && assignment.Classroom.TeacherId == userId);
    }
}
