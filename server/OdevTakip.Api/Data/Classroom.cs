namespace OdevTakip.Api.Data;

public class Classroom
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    /// <summary>Öğrencilerin sınıfa katılmak için girdiği benzersiz kod.</summary>
    public string JoinCode { get; set; } = string.Empty;

    public string TeacherId { get; set; } = string.Empty;
    public AppUser Teacher { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<ClassMembership> Members { get; set; } = [];
    public List<Assignment> Assignments { get; set; } = [];
}

public class ClassMembership
{
    public int ClassroomId { get; set; }
    public Classroom Classroom { get; set; } = null!;

    public string StudentId { get; set; } = string.Empty;
    public AppUser Student { get; set; } = null!;

    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}
