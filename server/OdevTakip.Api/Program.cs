using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OdevTakip.Api.Data;
using OdevTakip.Api.Email;
using OdevTakip.Api.Infrastructure;

// .env dosyasındaki gizli ayarları (SMTP şifresi vb.) ortam değişkeni olarak yükle.
DotEnv.Load(Directory.GetCurrentDirectory());

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

// Giriş: ASP.NET Core Identity + çerezle oturum. Şifreler Identity tarafından hash'lenir.
builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddIdentityCookies();

builder.Services.AddIdentityCore<AppUser>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddSignInManager()
    .AddErrorDescriber<TurkishIdentityErrorDescriber>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "odevtakip.auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
    // API olduğu için giriş sayfasına yönlendirmek yerine 401/403 döndür.
    options.Events.OnRedirectToLogin = ctx =>
    {
        ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };
    options.Events.OnRedirectToAccessDenied = ctx =>
    {
        ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    };
});

builder.Services.AddAuthorization();
builder.Services.AddSingleton<FileStorage>();

// E-posta: SMTP ayarlıysa gerçekten gönderir, değilse konsola yazar.
var smtp = builder.Configuration.GetSection("Email:Smtp").Get<SmtpOptions>() ?? new SmtpOptions();
builder.Services.AddSingleton(smtp);
if (smtp.IsConfigured)
    builder.Services.AddSingleton<IEmailSender, SmtpEmailSender>();
else
    builder.Services.AddSingleton<IEmailSender, ConsoleEmailSender>();
builder.Services.AddSingleton<EmailQueue>();
builder.Services.AddSingleton<EmailTemplates>();
builder.Services.AddScoped<AssignmentNotifier>();
builder.Services.AddHostedService<EmailBackgroundSender>();

builder.Services.AddSingleton(builder.Configuration.GetSection("Reminders").Get<ReminderOptions>() ?? new ReminderOptions());
builder.Services.AddHostedService<DueReminderService>();
builder.Services.AddControllers();

var app = builder.Build();

// Uygulama açılırken migration'ları uygula ve rolleri oluştur.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    foreach (var role in Roles.All)
    {
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }
}

// API cevapları kullanıcıya özel; tarayıcı önbelleğinde tutulmasın.
app.Logger.LogInformation(smtp.IsConfigured
    ? "E-posta: SMTP ({Host}) üzerinden gönderilecek."
    : "E-posta: SMTP ayarlı değil, e-postalar konsola yazılacak.", smtp.Host);

app.Use(async (ctx, next) =>
{
    ctx.Response.OnStarting(() =>
    {
        if (!ctx.Response.Headers.ContainsKey("Cache-Control"))
            ctx.Response.Headers.CacheControl = "no-store";
        return Task.CompletedTask;
    });
    await next();
});

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program;
