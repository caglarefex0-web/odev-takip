using System.ComponentModel.DataAnnotations;

namespace OdevTakip.Api.Contracts;

public class CreateAssignmentForm
{
    [Required(ErrorMessage = "Ödev başlığı zorunlu.")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "Başlık 2-200 karakter olmalı.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(5000, ErrorMessage = "Açıklama en fazla 5000 karakter olabilir.")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Son teslim tarihi zorunlu.")]
    public DateTimeOffset? DueAt { get; set; }

    public IFormFile? File { get; set; }
}

/// <param name="MySubmittedAt">Öğrenci için: kendi teslim zamanı (teslim etmediyse null).</param>
/// <param name="MyGrade">Öğrenci için: aldığı not (notlanmadıysa null).</param>
/// <param name="SubmittedCount">Öğretmen için: teslim eden öğrenci sayısı.</param>
/// <param name="StudentCount">Öğretmen için: sınıftaki öğrenci sayısı.</param>
public record AssignmentItem(
    int Id,
    int ClassroomId,
    string ClassName,
    string Title,
    string? Description,
    DateTime DueAt,
    DateTime CreatedAt,
    string? AttachmentFileName,
    bool IsOwner,
    DateTime? MySubmittedAt,
    int? MyGrade,
    int? SubmittedCount,
    int? StudentCount);
