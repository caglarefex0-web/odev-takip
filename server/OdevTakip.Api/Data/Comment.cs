namespace OdevTakip.Api.Data;

/// <summary>Ödevin altındaki soru-cevap mesajı; sınıftaki herkes görür.</summary>
public class Comment
{
    public int Id { get; set; }

    public int AssignmentId { get; set; }
    public Assignment Assignment { get; set; } = null!;

    public string AuthorId { get; set; } = string.Empty;
    public AppUser Author { get; set; } = null!;

    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
