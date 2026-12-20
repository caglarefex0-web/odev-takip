using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace OdevTakip.Api.Infrastructure;

public static class FileResultExtensions
{
    private static readonly FileExtensionContentTypeProvider ContentTypes = new();

    /// <summary>Saklanan dosyayı indirme olarak gönderir; bulunamazsa 404.</summary>
    public static IActionResult SendStoredFile(this ControllerBase controller, FileStorage storage, string storedName, string downloadName)
    {
        var path = storage.GetPath(storedName);
        if (path is null) return controller.NotFound();

        if (!ContentTypes.TryGetContentType(path, out var contentType))
            contentType = "application/octet-stream";

        // Dosya yetkiye bağlı; tarayıcı önbelleğinde kalıp aynı bilgisayardaki başka kullanıcıya sunulmasın.
        controller.Response.Headers.CacheControl = "private, no-store";
        return controller.PhysicalFile(path, contentType, downloadName);
    }
}
