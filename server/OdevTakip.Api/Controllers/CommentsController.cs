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
public class CommentsController(AppDbContext db) : ControllerBase
{
    /// <summary>Ödevin altındaki soru-cevap mesajları (sınıfın öğretmeni ve öğrencileri görür).</summary>
    [HttpGet("assignments/{id:int}/comments")]
    public async Task<ActionResult<List<CommentItem>>> List(int id)
    {
        var userId = User.GetUserId();
        var teacherId = await AccessibleTeacherId(id, userId);
        if (teacherId is null) return NotFound();

        var items = await db.Comments
            .Where(c => c.AssignmentId == id)
            .OrderBy(c => c.CreatedAt)
            .Select(c => new CommentItem(
                c.Id,
                c.Author.FullName,
                c.AuthorId == teacherId,
                c.AuthorId == userId,
                c.AuthorId == userId || teacherId == userId,
                c.Content,
                c.CreatedAt))
            .ToListAsync();
        return Ok(items);
    }

    [HttpPost("assignments/{id:int}/comments")]
    public async Task<ActionResult<CommentItem>> Create(int id, CreateCommentRequest request)
    {
        var userId = User.GetUserId();
        var teacherId = await AccessibleTeacherId(id, userId);
        if (teacherId is null) return NotFound();

        var content = request.Content.Trim();
        if (content.Length == 0)
        {
            ModelState.AddModelError(nameof(request.Content), "Mesaj boş olamaz.");
            return ValidationProblem(ModelState);
        }

        var comment = new Comment { AssignmentId = id, AuthorId = userId, Content = content };
        db.Comments.Add(comment);
        await db.SaveChangesAsync();

        var authorName = await db.Users.Where(u => u.Id == userId).Select(u => u.FullName).FirstAsync();
        return Ok(new CommentItem(comment.Id, authorName, userId == teacherId, true, true, comment.Content, comment.CreatedAt));
    }

    /// <summary>Mesajı yazan kişi ya da sınıfın öğretmeni silebilir.</summary>
    [HttpDelete("comments/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = User.GetUserId();
        var comment = await db.Comments
            .FirstOrDefaultAsync(c => c.Id == id &&
                (c.AuthorId == userId || c.Assignment.Classroom.TeacherId == userId));
        if (comment is null) return NotFound();

        db.Comments.Remove(comment);
        await db.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Kullanıcı ödevin sınıfına erişebiliyorsa sınıfın öğretmeninin kimliğini, aksi halde null döner.</summary>
    private Task<string?> AccessibleTeacherId(int assignmentId, string userId) =>
        db.Assignments
            .Where(a => a.Id == assignmentId &&
                (a.Classroom.TeacherId == userId || a.Classroom.Members.Any(m => m.StudentId == userId)))
            .Select(a => a.Classroom.TeacherId)
            .FirstOrDefaultAsync();
}
