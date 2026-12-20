using System.Net;
using System.Net.Mail;
using System.Threading.Channels;

namespace OdevTakip.Api.Email;

public record EmailMessage(string To, string ToName, string Subject, string TextBody, string HtmlBody);

public class SmtpOptions
{
    public string? Host { get; set; }
    public int Port { get; set; } = 587;
    public string? User { get; set; }
    public string? Password { get; set; }
    public bool EnableSsl { get; set; } = true;
    public string? From { get; set; }
    public string FromName { get; set; } = "Ödev Takip";

    public bool IsConfigured => !string.IsNullOrWhiteSpace(Host) && !string.IsNullOrWhiteSpace(From);
}

public interface IEmailSender
{
    Task SendAsync(EmailMessage message, CancellationToken ct);
}

/// <summary>SMTP ayarı yoksa kullanılır: e-postayı göndermez, konsola yazar.</summary>
public class ConsoleEmailSender(ILogger<ConsoleEmailSender> logger) : IEmailSender
{
    public Task SendAsync(EmailMessage message, CancellationToken ct)
    {
        logger.LogInformation(
            "[E-POSTA - gönderilmedi, SMTP ayarlı değil]\nKime: {Name} <{To}>\nKonu: {Subject}\n{Body}",
            message.ToName, message.To, message.Subject, message.TextBody);
        return Task.CompletedTask;
    }
}

public class SmtpEmailSender(SmtpOptions options) : IEmailSender
{
    public async Task SendAsync(EmailMessage message, CancellationToken ct)
    {
        using var client = new SmtpClient(options.Host, options.Port)
        {
            EnableSsl = options.EnableSsl,
            Credentials = string.IsNullOrEmpty(options.User) ? null : new NetworkCredential(options.User, options.Password),
        };

        using var mail = new MailMessage
        {
            From = new MailAddress(options.From!, options.FromName),
            Subject = message.Subject,
            Body = message.HtmlBody,
            IsBodyHtml = true,
        };
        mail.To.Add(new MailAddress(message.To, message.ToName));
        mail.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(message.TextBody, null, "text/plain"));

        await client.SendMailAsync(mail, ct);
    }
}

/// <summary>
/// E-postalar istek içinde gönderilmez; kuyruğa atılır ve arka planda tek tek gönderilir.
/// Böylece öğretmen ödev verirken 30 öğrenciye e-posta gitmesini beklemez.
/// </summary>
public class EmailQueue
{
    private readonly Channel<EmailMessage> _channel = Channel.CreateUnbounded<EmailMessage>();

    public void Enqueue(EmailMessage message) => _channel.Writer.TryWrite(message);

    public ChannelReader<EmailMessage> Reader => _channel.Reader;
}

public class EmailBackgroundSender(EmailQueue queue, IEmailSender sender, ILogger<EmailBackgroundSender> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var message in queue.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                await sender.SendAsync(message, stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // Tek bir e-postanın hatası diğerlerini durdurmasın.
                logger.LogWarning(ex, "E-posta gönderilemedi: {To} / {Subject}", message.To, message.Subject);
            }
        }
    }
}
