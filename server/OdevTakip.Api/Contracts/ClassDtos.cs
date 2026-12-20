using System.ComponentModel.DataAnnotations;

namespace OdevTakip.Api.Contracts;

public record CreateClassRequest(
    [Required(ErrorMessage = "Sınıf adı zorunlu.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Sınıf adı 2-100 karakter olmalı.")]
    string Name,

    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    string? Description);

public record JoinClassRequest(
    [Required(ErrorMessage = "Katılım kodu zorunlu.")]
    [StringLength(20, ErrorMessage = "Geçersiz katılım kodu.")]
    string Code);

public record ClassSummary(
    int Id,
    string Name,
    string? Description,
    string TeacherName,
    int StudentCount,
    string? JoinCode);

public record StudentInfo(string Id, string FullName, string Email, DateTime JoinedAt);

public record ClassDetail(
    int Id,
    string Name,
    string? Description,
    string TeacherName,
    bool IsOwner,
    string? JoinCode,
    int StudentCount,
    IReadOnlyList<StudentInfo> Students);
