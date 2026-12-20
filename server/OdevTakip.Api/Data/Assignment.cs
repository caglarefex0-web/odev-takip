namespace OdevTakip.Api.Data;

public class Assignment
{
    public int Id { get; set; }

    public int ClassroomId { get; set; }
    public Classroom Classroom { get; set; } = null!;

    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    /// <summary>Son teslim tarihi (UTC).</summary>
    public DateTime DueAt { get; set; }

    /// <summary>Öğretmenin eklediği dosya: sunucudaki saklama adı ve kullanıcıya görünen ad.</summary>
    public string? AttachmentStoredName { get; set; }
    public string? AttachmentFileName { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Son tarih hatırlatması gönderildiyse zamanı; aynı hatırlatma iki kez gitmesin.</summary>
    public DateTime? ReminderSentAt { get; set; }

    public List<Submission> Submissions { get; set; } = [];
    public List<Comment> Comments { get; set; } = [];
}
