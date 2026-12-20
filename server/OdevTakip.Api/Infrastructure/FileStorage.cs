namespace OdevTakip.Api.Infrastructure;

/// <summary>
/// Yüklenen dosyaları sunucudaki "uploads" klasöründe saklar.
/// Dosyalar rastgele adla kaydedilir; orijinal ad yalnızca veritabanında tutulur.
/// Klasör web'e açık değildir, dosyalar yetki kontrolü yapan uçlardan indirilir.
/// </summary>
public class FileStorage
{
    public const long MaxBytes = 10 * 1024 * 1024; // 10 MB

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf", ".doc", ".docx", ".ppt", ".pptx", ".xls", ".xlsx", ".txt", ".zip", ".rar",
        ".png", ".jpg", ".jpeg", ".gif", ".webp",
    };

    private readonly string _root;

    public FileStorage(IWebHostEnvironment env, IConfiguration config)
    {
        var configured = config["Storage:UploadsPath"];
        _root = Path.GetFullPath(string.IsNullOrWhiteSpace(configured)
            ? Path.Combine(env.ContentRootPath, "uploads")
            : configured);
        Directory.CreateDirectory(_root);
    }

    public static string AllowedExtensionsText => string.Join(", ", AllowedExtensions.Order());

    /// <summary>Dosyayı doğrular; sorun varsa Türkçe hata mesajı döner, yoksa null.</summary>
    public static string? Validate(IFormFile file)
    {
        if (file.Length == 0) return "Dosya boş.";
        if (file.Length > MaxBytes) return "Dosya en fazla 10 MB olabilir.";
        var ext = Path.GetExtension(file.FileName);
        if (string.IsNullOrEmpty(ext) || !AllowedExtensions.Contains(ext))
            return $"Bu dosya türü desteklenmiyor. İzin verilenler: {AllowedExtensionsText}";
        return null;
    }

    public async Task<string> SaveAsync(IFormFile file, CancellationToken ct = default)
    {
        var storedName = $"{Guid.NewGuid():N}{Path.GetExtension(file.FileName).ToLowerInvariant()}";
        var path = Path.Combine(_root, storedName);
        await using var stream = File.Create(path);
        await file.CopyToAsync(stream, ct);
        return storedName;
    }

    /// <summary>Hazır içerikten dosya kaydeder (demo verileri için).</summary>
    public async Task<string> SaveBytesAsync(string fileName, byte[] content, CancellationToken ct = default)
    {
        var storedName = $"{Guid.NewGuid():N}{Path.GetExtension(fileName).ToLowerInvariant()}";
        await File.WriteAllBytesAsync(Path.Combine(_root, storedName), content, ct);
        return storedName;
    }

    public string? GetPath(string storedName)
    {
        // Yol geçişi (../) saldırılarına karşı yalnızca dosya adını kabul et.
        if (storedName != Path.GetFileName(storedName)) return null;
        var path = Path.Combine(_root, storedName);
        return File.Exists(path) ? path : null;
    }

    public void Delete(string? storedName)
    {
        if (string.IsNullOrEmpty(storedName)) return;
        var path = GetPath(storedName);
        if (path is not null) File.Delete(path);
    }

    public static string SafeDisplayName(string fileName)
    {
        var name = Path.GetFileName(fileName).Trim();
        if (name.Length > 150) name = name[..100] + Path.GetExtension(name);
        return string.IsNullOrWhiteSpace(name) ? "dosya" : name;
    }
}
