using System.Security.Cryptography;

namespace OdevTakip.Api.Infrastructure;

public static class JoinCodeGenerator
{
    // Karıştırılabilecek karakterler (0/O, 1/I/L) çıkarıldı; kod tahtaya yazılıp sözlü söylenebilsin.
    private const string Alphabet = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";
    public const int Length = 6;

    public static string Create() =>
        string.Create(Length, 0, (span, _) =>
        {
            for (var i = 0; i < span.Length; i++)
                span[i] = Alphabet[RandomNumberGenerator.GetInt32(Alphabet.Length)];
        });

    public static string Normalize(string code) =>
        new(code.Trim().ToUpperInvariant().Where(char.IsLetterOrDigit).ToArray());
}
