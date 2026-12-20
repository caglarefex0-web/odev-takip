using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using OdevTakip.Api.Email;

namespace OdevTakip.Api.Tests;

/// <summary>Gönderilen e-postaları bir listede toplar.</summary>
public class CapturingEmailSender : IEmailSender
{
    public ConcurrentQueue<EmailMessage> Sent { get; } = new();

    public Task SendAsync(EmailMessage message, CancellationToken ct)
    {
        Sent.Enqueue(message);
        return Task.CompletedTask;
    }
}

/// <summary>
/// API'yi bellekte çalıştırır. Her örnek kendi geçici SQLite dosyasını ve uploads klasörünü kullanır.
/// </summary>
public class TestApp(bool seedDemo = false) : WebApplicationFactory<Program>
{
    private readonly string _dir = CreateTempDir();

    public CapturingEmailSender Emails { get; } = new();

    private static string CreateTempDir()
    {
        var dir = Path.Combine(Path.GetTempPath(), "odevtakip-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        return dir;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Default", $"Data Source={Path.Combine(_dir, "test.db")}");
        builder.UseSetting("Storage:UploadsPath", Path.Combine(_dir, "uploads"));
        // Testler boş veritabanıyla başlar; demo verileri ayrı bir testte denenir.
        builder.UseSetting("Demo:Seed", seedDemo ? "true" : "false");
        // Arka plandaki hatırlatma servisi testlerde kendiliğinden çalışmasın; testler elle çağırır.
        builder.UseSetting("Reminders:CheckIntervalSeconds", "86400");

        builder.ConfigureTestServices(services =>
        {
            services.AddSingleton<IEmailSender>(Emails);
            services.AddSingleton(new ReminderOptions { WindowHours = 24, CheckIntervalSeconds = 86400 });
        });
    }

    /// <summary>Kendi çerezini tutan yeni bir istemci (her kullanıcı için ayrı).</summary>
    public HttpClient NewClient() =>
        CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = true, AllowAutoRedirect = false });

    /// <summary>Yeni kullanıcı kaydeder ve giriş yapmış istemciyi döndürür.</summary>
    public async Task<HttpClient> RegisterAsync(string email, string role, string fullName = "Test Kullanıcı")
    {
        var client = NewClient();
        var res = await client.PostAsJsonAsync("/api/auth/register",
            new { fullName, email, password = "Deneme1234", role });
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        return client;
    }

    public async Task<T> ServiceAsync<T>(Func<IServiceProvider, Task<T>> action)
    {
        using var scope = Services.CreateScope();
        return await action(scope.ServiceProvider);
    }

    /// <summary>Kuyruktaki e-postaların arka planda gönderilmesini bekler.</summary>
    public async Task WaitForEmailsAsync(int expectedCount, int timeoutMs = 3000)
    {
        var until = DateTime.UtcNow.AddMilliseconds(timeoutMs);
        while (Emails.Sent.Count < expectedCount && DateTime.UtcNow < until)
            await Task.Delay(25);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (!disposing) return;
        SqliteConnection.ClearAllPools();
        try { Directory.Delete(_dir, recursive: true); } catch (IOException) { /* geçici klasör, önemli değil */ }
    }
}
