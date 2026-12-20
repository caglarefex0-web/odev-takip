using System.ComponentModel.DataAnnotations;

namespace OdevTakip.Api.Contracts;

public record CreateCommentRequest(
    [Required(ErrorMessage = "Mesaj boş olamaz.")]
    [StringLength(2000, MinimumLength = 1, ErrorMessage = "Mesaj en fazla 2000 karakter olabilir.")]
    string Content);

public record CommentItem(
    int Id,
    string AuthorName,
    bool IsTeacher,
    bool IsMine,
    bool CanDelete,
    string Content,
    DateTime CreatedAt);
