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

public record AssignmentItem(
    int Id,
    int ClassroomId,
    string ClassName,
    string Title,
    string? Description,
    DateTime DueAt,
    DateTime CreatedAt,
    string? AttachmentFileName,
    bool IsOwner);
