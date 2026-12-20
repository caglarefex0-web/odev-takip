namespace OdevTakip.Api.Data;

public class Submission
{
    public int Id { get; set; }

    public int AssignmentId { get; set; }
    public Assignment Assignment { get; set; } = null!;

    public string StudentId { get; set; } = string.Empty;
    public AppUser Student { get; set; } = null!;

    /// <summary>Sunucudaki saklama adı ve kullanıcıya görünen dosya adı.</summary>
    public string StoredName { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;

    /// <summary>Öğrencinin teslimle birlikte yazdığı kısa not (isteğe bağlı).</summary>
    public string? Note { get; set; }

    /// <summary>Son teslim zamanı (yeniden teslimde güncellenir), UTC.</summary>
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

    // Notlandırma (6. adım)
    public int? Grade { get; set; }
    public string? Feedback { get; set; }
    public DateTime? GradedAt { get; set; }
}
