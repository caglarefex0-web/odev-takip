using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OdevTakip.Api.Contracts;
using OdevTakip.Api.Data;
using OdevTakip.Api.Infrastructure;

namespace OdevTakip.Api.Controllers;

[ApiController]
[Authorize]
[Route("api")]
public class SubmissionsController(AppDbContext db, FileStorage storage) : ControllerBase
{
    private static MySubmission ToMine(Submission s, DateTime dueAt) =>
        new(s.Id, s.FileName, s.Note, s.SubmittedAt, s.SubmittedAt > dueAt, s.Grade, s.Feedback, s.GradedAt);

    /// <summary>Öğrencinin bu ödevdeki kendi teslimi (yoksa 204).</summary>
    [HttpGet("assignments/{id:int}/my-submission")]
    [Authorize(Roles = Roles.Student)]
    public async Task<ActionResult<MySubmission?>> GetMine(int id)
    {
        var userId = User.GetUserId();
        var assignment = await MemberAssignment(id, userId);
        if (assignment is null) return NotFound();

        var submission = await db.Submissions.FirstOrDefaultAsync(s => s.AssignmentId == id && s.StudentId == userId);
        return submission is null ? NoContent() : Ok(ToMine(submission, assignment.DueAt));
    }

    /// <summary>Teslim et ya da yeniden teslim et (notlanmamışsa eski dosyanın yerine geçer).</summary>
    [HttpPost("assignments/{id:int}/submission")]
    [Authorize(Roles = Roles.Student)]
    [RequestSizeLimit(FileStorage.MaxBytes + 1024 * 1024)]
    public async Task<ActionResult<MySubmission>> Submit(int id, [FromForm] SubmitForm form)
    {
        var userId = User.GetUserId();
        var assignment = await MemberAssignment(id, userId);
        if (assignment is null) return NotFound();

        if (form.File is not null && FileStorage.Validate(form.File) is { } fileError)
            ModelState.AddModelError(nameof(form.File), fileError);
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var submission = await db.Submissions.FirstOrDefaultAsync(s => s.AssignmentId == id && s.StudentId == userId);
        if (submission?.Grade is not null)
            return Problem(statusCode: 409, title: "Bu ödev notlandırıldı, artık değiştirilemez.");

        var storedName = await storage.SaveAsync(form.File!, HttpContext.RequestAborted);
        var oldFile = submission?.StoredName;

        if (submission is null)
        {
            submission = new Submission { AssignmentId = id, StudentId = userId };
            db.Submissions.Add(submission);
        }
        submission.StoredName = storedName;
        submission.FileName = FileStorage.SafeDisplayName(form.File!.FileName);
        submission.Note = string.IsNullOrWhiteSpace(form.Note) ? null : form.Note.Trim();
        submission.SubmittedAt = DateTime.UtcNow;

        try
        {
            await db.SaveChangesAsync();
        }
        catch
        {
            storage.Delete(storedName);
            throw;
        }
        storage.Delete(oldFile);

        return Ok(ToMine(submission, assignment.DueAt));
    }

    /// <summary>Teslimi geri al (notlanmamışsa).</summary>
    [HttpDelete("assignments/{id:int}/submission")]
    [Authorize(Roles = Roles.Student)]
    public async Task<IActionResult> Withdraw(int id)
    {
        var userId = User.GetUserId();
        var submission = await db.Submissions.FirstOrDefaultAsync(s => s.AssignmentId == id && s.StudentId == userId);
        if (submission is null) return NotFound();
        if (submission.Grade is not null)
            return Problem(statusCode: 409, title: "Bu ödev notlandırıldı, teslim geri alınamaz.");

        db.Submissions.Remove(submission);
        await db.SaveChangesAsync();
        storage.Delete(submission.StoredName);
        return NoContent();
    }

    /// <summary>Öğretmen: sınıftaki her öğrencinin bu ödevdeki teslim durumu.</summary>
    [HttpGet("assignments/{id:int}/submissions")]
    [Authorize(Roles = Roles.Teacher)]
    public async Task<ActionResult<SubmissionsOverview>> Overview(int id)
    {
        var userId = User.GetUserId();
        var assignment = await db.Assignments
            .Where(a => a.Id == id && a.Classroom.TeacherId == userId)
            .Select(a => new { a.Id, a.Title, a.DueAt, a.ClassroomId })
            .FirstOrDefaultAsync();
        if (assignment is null) return NotFound();

        var students = await db.ClassMemberships
            .Where(m => m.ClassroomId == assignment.ClassroomId)
            .Select(m => new { m.StudentId, m.Student.FullName, m.Student.Email })
            .ToListAsync();
        var submissions = await db.Submissions
            .Where(s => s.AssignmentId == id)
            .ToDictionaryAsync(s => s.StudentId);

        var rows = students
            .Select(st =>
            {
                submissions.TryGetValue(st.StudentId, out var s);
                var status = s is null ? "missing" : s.SubmittedAt > assignment.DueAt ? "late" : "submitted";
                return new SubmissionRow(st.StudentId, st.FullName, st.Email!, status, s?.Id, s?.FileName,
                    s?.Note, s?.SubmittedAt, s?.Grade, s?.Feedback);
            })
            // Önce teslim etmeyenler, sonra isme göre
            .OrderBy(r => r.Status == "missing" ? 0 : 1)
            .ThenBy(r => r.StudentName, StringComparer.Create(new System.Globalization.CultureInfo("tr-TR"), true))
            .ToList();

        return Ok(new SubmissionsOverview(
            assignment.Id,
            assignment.Title,
            assignment.DueAt,
            rows.Count,
            rows.Count(r => r.Status != "missing"),
            rows.Count(r => r.Status == "late"),
            rows));
    }

    /// <summary>Öğretmen teslime not ve geri bildirim verir (tekrar çağrılırsa günceller).</summary>
    [HttpPut("submissions/{id:int}/grade")]
    [Authorize(Roles = Roles.Teacher)]
    public async Task<ActionResult<GradeResponse>> Grade(int id, GradeRequest request)
    {
        var userId = User.GetUserId();
        var submission = await db.Submissions
            .FirstOrDefaultAsync(s => s.Id == id && s.Assignment.Classroom.TeacherId == userId);
        if (submission is null) return NotFound();

        submission.Grade = request.Grade!.Value;
        submission.Feedback = string.IsNullOrWhiteSpace(request.Feedback) ? null : request.Feedback.Trim();
        submission.GradedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return Ok(new GradeResponse(submission.Id, submission.Grade.Value, submission.Feedback, submission.GradedAt.Value));
    }

    /// <summary>Teslim dosyasını indir: yalnızca ödevin öğretmeni ya da teslimi yapan öğrenci.</summary>
    [HttpGet("submissions/{id:int}/file")]
    public async Task<IActionResult> Download(int id)
    {
        var userId = User.GetUserId();
        var s = await db.Submissions
            .Where(s => s.Id == id && (s.StudentId == userId || s.Assignment.Classroom.TeacherId == userId))
            .Select(s => new { s.StoredName, s.FileName, StudentName = s.Student.FullName })
            .FirstOrDefaultAsync();
        if (s is null) return NotFound();

        return this.SendStoredFile(storage, s.StoredName, s.FileName);
    }

    /// <summary>Öğrencinin üyesi olduğu sınıftaki ödev.</summary>
    private Task<Assignment?> MemberAssignment(int id, string userId) =>
        db.Assignments.FirstOrDefaultAsync(a => a.Id == id && a.Classroom.Members.Any(m => m.StudentId == userId));
}
