using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OdevTakip.Api.Contracts;
using OdevTakip.Api.Data;
using OdevTakip.Api.Infrastructure;

namespace OdevTakip.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/classes")]
public class ClassesController(AppDbContext db) : ControllerBase
{
    /// <summary>Öğretmen: kendi açtığı sınıflar. Öğrenci: katıldığı sınıflar.</summary>
    [HttpGet]
    public async Task<ActionResult<List<ClassSummary>>> List()
    {
        var userId = User.GetUserId();
        var isTeacher = User.IsInRole(Roles.Teacher);

        var query = isTeacher
            ? db.Classrooms.Where(c => c.TeacherId == userId)
            : db.Classrooms.Where(c => c.Members.Any(m => m.StudentId == userId));

        var list = await query
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new ClassSummary(
                c.Id,
                c.Name,
                c.Description,
                c.Teacher.FullName,
                c.Members.Count,
                isTeacher ? c.JoinCode : null))
            .ToListAsync();

        return Ok(list);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Teacher)]
    public async Task<ActionResult<ClassSummary>> Create(CreateClassRequest request)
    {
        var userId = User.GetUserId();

        // Kod çakışması çok düşük ihtimal ama yine de benzersiz olana kadar dene.
        string code;
        do code = JoinCodeGenerator.Create();
        while (await db.Classrooms.AnyAsync(c => c.JoinCode == code));

        var classroom = new Classroom
        {
            Name = request.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            JoinCode = code,
            TeacherId = userId,
        };
        db.Classrooms.Add(classroom);
        await db.SaveChangesAsync();

        var teacherName = await db.Users.Where(u => u.Id == userId).Select(u => u.FullName).FirstAsync();
        return CreatedAtAction(nameof(Get), new { id = classroom.Id },
            new ClassSummary(classroom.Id, classroom.Name, classroom.Description, teacherName, 0, classroom.JoinCode));
    }

    [HttpPost("join")]
    [Authorize(Roles = Roles.Student)]
    public async Task<ActionResult<ClassSummary>> Join(JoinClassRequest request)
    {
        var userId = User.GetUserId();
        var code = JoinCodeGenerator.Normalize(request.Code);

        var classroom = await db.Classrooms
            .Include(c => c.Teacher)
            .FirstOrDefaultAsync(c => c.JoinCode == code);
        if (classroom is null)
            return Problem(statusCode: 404, title: "Bu koda ait bir sınıf bulunamadı. Kodu kontrol edin.");

        var alreadyMember = await db.ClassMemberships.AnyAsync(m => m.ClassroomId == classroom.Id && m.StudentId == userId);
        if (alreadyMember)
            return Problem(statusCode: 409, title: $"Zaten '{classroom.Name}' sınıfındasınız.");

        db.ClassMemberships.Add(new ClassMembership { ClassroomId = classroom.Id, StudentId = userId });
        await db.SaveChangesAsync();

        var count = await db.ClassMemberships.CountAsync(m => m.ClassroomId == classroom.Id);
        return Ok(new ClassSummary(classroom.Id, classroom.Name, classroom.Description, classroom.Teacher.FullName, count, null));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClassDetail>> Get(int id)
    {
        var userId = User.GetUserId();
        var classroom = await db.Classrooms
            .Include(c => c.Teacher)
            .Include(c => c.Members).ThenInclude(m => m.Student)
            .AsSplitQuery()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (classroom is null) return NotFound();

        var isOwner = classroom.TeacherId == userId;
        var isMember = classroom.Members.Any(m => m.StudentId == userId);
        // Başkasının sınıfını "yok" gibi göster; sınıfın varlığı bile sızmasın.
        if (!isOwner && !isMember) return NotFound();

        var students = isOwner
            ? classroom.Members
                .OrderBy(m => m.Student.FullName)
                .Select(m => new StudentInfo(m.StudentId, m.Student.FullName, m.Student.Email!, m.JoinedAt))
                .ToList()
            : [];

        return Ok(new ClassDetail(
            classroom.Id,
            classroom.Name,
            classroom.Description,
            classroom.Teacher.FullName,
            isOwner,
            isOwner ? classroom.JoinCode : null,
            classroom.Members.Count,
            students));
    }

    /// <summary>Öğretmen bir öğrenciyi sınıftan çıkarır.</summary>
    [HttpDelete("{id:int}/students/{studentId}")]
    [Authorize(Roles = Roles.Teacher)]
    public async Task<IActionResult> RemoveStudent(int id, string studentId)
    {
        var userId = User.GetUserId();
        var membership = await db.ClassMemberships
            .FirstOrDefaultAsync(m => m.ClassroomId == id && m.StudentId == studentId && m.Classroom.TeacherId == userId);
        if (membership is null) return NotFound();

        db.ClassMemberships.Remove(membership);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
