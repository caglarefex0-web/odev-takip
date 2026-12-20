using System.ComponentModel.DataAnnotations;

namespace OdevTakip.Api.Contracts;

public class SubmitForm
{
    [Required(ErrorMessage = "Teslim için bir dosya seçin.")]
    public IFormFile? File { get; set; }

    [StringLength(1000, ErrorMessage = "Not en fazla 1000 karakter olabilir.")]
    public string? Note { get; set; }
}

public record GradeRequest(
    [Required(ErrorMessage = "Not zorunlu.")]
    [Range(0, 100, ErrorMessage = "Not 0 ile 100 arasında olmalı.")]
    int? Grade,

    [StringLength(2000, ErrorMessage = "Geri bildirim en fazla 2000 karakter olabilir.")]
    string? Feedback);

public record GradeResponse(int SubmissionId, int Grade, string? Feedback, DateTime GradedAt);

public record MySubmission(
    int Id,
    string FileName,
    string? Note,
    DateTime SubmittedAt,
    bool IsLate,
    int? Grade,
    string? Feedback,
    DateTime? GradedAt);

/// <param name="Status">"submitted" (zamanında), "late" (geç) ya da "missing" (teslim edilmedi).</param>
public record SubmissionRow(
    string StudentId,
    string StudentName,
    string StudentEmail,
    string Status,
    int? SubmissionId,
    string? FileName,
    string? Note,
    DateTime? SubmittedAt,
    int? Grade,
    string? Feedback);

public record SubmissionsOverview(
    int AssignmentId,
    string Title,
    DateTime DueAt,
    int StudentCount,
    int SubmittedCount,
    int LateCount,
    IReadOnlyList<SubmissionRow> Rows);
