using System.ComponentModel.DataAnnotations;

namespace OdevTakip.Api.Contracts;

public record RegisterRequest(
    [Required(ErrorMessage = "Ad soyad zorunlu.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Ad soyad 2-100 karakter olmalı.")]
    string FullName,

    [Required(ErrorMessage = "E-posta zorunlu.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
    [StringLength(256)]
    string Email,

    [Required(ErrorMessage = "Şifre zorunlu.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Şifre en az 8 karakter olmalı.")]
    string Password,

    [Required(ErrorMessage = "Rol seçin.")]
    [RegularExpression("^(Teacher|Student)$", ErrorMessage = "Rol Öğretmen ya da Öğrenci olmalı.")]
    string Role);

public record LoginRequest(
    [Required(ErrorMessage = "E-posta zorunlu.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
    string Email,

    [Required(ErrorMessage = "Şifre zorunlu.")]
    string Password);

public record UserResponse(string Id, string FullName, string Email, string Role);
