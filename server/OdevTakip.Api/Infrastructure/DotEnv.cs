namespace OdevTakip.Api.Infrastructure;

/// <summary>
/// Basit .env okuyucu: proje klasöründen yukarı doğru ilk bulunan .env dosyasındaki
/// ANAHTAR=DEĞER satırlarını ortam değişkeni olarak yükler. Zaten tanımlı olan değişkenlerin üzerine yazmaz.
/// ASP.NET, "Email__Smtp__Host" gibi çift alt çizgili adları "Email:Smtp:Host" ayarı olarak okur.
/// </summary>
public static class DotEnv
{
    public static string? Load(string startDirectory, int maxLevelsUp = 4)
    {
        var dir = new DirectoryInfo(startDirectory);
        for (var i = 0; i <= maxLevelsUp && dir is not null; i++, dir = dir.Parent)
        {
            var path = Path.Combine(dir.FullName, ".env");
            if (!File.Exists(path)) continue;

            foreach (var raw in File.ReadAllLines(path))
            {
                var line = raw.Trim();
                if (line.Length == 0 || line.StartsWith('#')) continue;
                var eq = line.IndexOf('=');
                if (eq <= 0) continue;

                var key = line[..eq].Trim();
                var value = line[(eq + 1)..].Trim();
                if (value.Length >= 2 && (value[0] == '"' && value[^1] == '"' || value[0] == '\'' && value[^1] == '\''))
                    value = value[1..^1];

                if (Environment.GetEnvironmentVariable(key) is null)
                    Environment.SetEnvironmentVariable(key, value);
            }
            return path;
        }
        return null;
    }
}
