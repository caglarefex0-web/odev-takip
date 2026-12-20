using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Unicode;

namespace OdevTakip.Api.Email;

/// <summary>Bildirim e-postalarının Türkçe metinleri. Kullanıcı girdisi HTML'e kodlanarak yazılır.</summary>
public class EmailTemplates(IConfiguration config)
{
    private static readonly CultureInfo Tr = new("tr-TR");

    private static readonly TimeZoneInfo TurkeyTime = FindTurkeyTimeZone();

    private string BaseUrl => (config["App:BaseUrl"] ?? "http://localhost:5173").TrimEnd('/');

    public record AssignmentInfo(int Id, string Title, string ClassName, string TeacherName, DateTime DueAtUtc);

    public EmailMessage NewAssignment(string toEmail, string toName, AssignmentInfo a)
    {
        var due = FormatDue(a.DueAtUtc);
        var link = $"{BaseUrl}/odevler/{a.Id}";
        var subject = $"Yeni ödev: {a.Title} ({a.ClassName})";

        var text =
            $"Merhaba {toName},\n\n" +
            $"{a.TeacherName}, {a.ClassName} sınıfına yeni bir ödev verdi.\n\n" +
            $"Ödev: {a.Title}\n" +
            $"Son teslim: {due}\n\n" +
            $"Ödevi görmek ve teslim etmek için: {link}\n\n" +
            "Ödev Takip";

        var html = Layout(
            $"<p>Merhaba {E(toName)},</p>" +
            $"<p><strong>{E(a.TeacherName)}</strong>, <strong>{E(a.ClassName)}</strong> sınıfına yeni bir ödev verdi.</p>" +
            InfoBox(a.Title, due) +
            Button(link, "Ödevi görüntüle"));

        return new EmailMessage(toEmail, toName, subject, text, html);
    }

    public EmailMessage DueReminder(string toEmail, string toName, AssignmentInfo a, int windowHours)
    {
        var due = FormatDue(a.DueAtUtc);
        var link = $"{BaseUrl}/odevler/{a.Id}";
        var subject = $"Hatırlatma: \"{a.Title}\" ödevinin teslimine {windowHours} saatten az kaldı";

        var text =
            $"Merhaba {toName},\n\n" +
            $"{a.ClassName} sınıfındaki \"{a.Title}\" ödevini henüz teslim etmediniz.\n" +
            $"Son teslim: {due}\n\n" +
            $"Teslim etmek için: {link}\n\n" +
            "Ödev Takip";

        var html = Layout(
            $"<p>Merhaba {E(toName)},</p>" +
            $"<p><strong>{E(a.ClassName)}</strong> sınıfındaki ödevi henüz teslim etmediniz. Son teslime <strong>{windowHours} saatten az</strong> kaldı.</p>" +
            InfoBox(a.Title, due) +
            Button(link, "Şimdi teslim et"));

        return new EmailMessage(toEmail, toName, subject, text, html);
    }

    private static string FormatDue(DateTime utc) =>
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), TurkeyTime)
            .ToString("d MMMM yyyy dddd, HH:mm", Tr);

    // < > & " ' kodlanır; Türkçe karakterler olduğu gibi kalır (WebUtility bunları &#252; gibi kodluyor).
    private static readonly HtmlEncoder Html = HtmlEncoder.Create(UnicodeRanges.All);

    private static string E(string s) => Html.Encode(s);

    private static string InfoBox(string title, string due) =>
        "<div style=\"border:1px solid #e3e6ee;border-radius:10px;padding:14px 16px;margin:16px 0;background:#f5f7fb\">" +
        $"<div style=\"font-size:17px;font-weight:700;margin-bottom:6px\">{E(title)}</div>" +
        $"<div style=\"color:#b42318\">⏰ Son teslim: {E(due)}</div></div>";

    private static string Button(string href, string label) =>
        $"<p><a href=\"{E(href)}\" style=\"display:inline-block;background:#3758f9;color:#fff;padding:10px 18px;border-radius:8px;text-decoration:none;font-weight:600\">{E(label)}</a></p>";

    private static string Layout(string body) =>
        "<div style=\"font-family:Segoe UI,Roboto,Arial,sans-serif;color:#1d2433;max-width:560px;margin:auto;line-height:1.5\">" +
        "<h2 style=\"margin:0 0 16px\">📚 Ödev Takip</h2>" + body +
        "<p style=\"color:#667085;font-size:12px;margin-top:24px\">Bu e-postayı Ödev Takip'teki bir sınıfa kayıtlı olduğunuz için aldınız.</p></div>";

    private static TimeZoneInfo FindTurkeyTimeZone()
    {
        foreach (var id in new[] { "Europe/Istanbul", "Turkey Standard Time" })
        {
            try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
            catch (TimeZoneNotFoundException) { }
        }
        return TimeZoneInfo.CreateCustomTimeZone("TRT", TimeSpan.FromHours(3), "Türkiye", "Türkiye");
    }
}
