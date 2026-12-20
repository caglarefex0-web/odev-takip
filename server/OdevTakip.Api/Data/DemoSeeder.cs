using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OdevTakip.Api.Infrastructure;

namespace OdevTakip.Api.Data;

/// <summary>
/// Veritabanı boşsa (hiç kullanıcı yoksa) örnek öğretmen, öğrenciler, sınıf, ödevler, teslimler ve
/// soru-cevaplar oluşturur. Tarihler ilk açılış anına göre ayarlanır, böylece hoca projeyi ne zaman
/// açarsa açsın "yaklaşan", "acil" ve "süresi dolmuş" ödevler görünür.
/// </summary>
public static class DemoSeeder
{
    public const string Password = "Demo1234";
    public const string TeacherEmail = "ogretmen@odevtakip.demo";
    public const string StudentEmail = "ogrenci@odevtakip.demo";

    public static async Task SeedAsync(IServiceProvider services, ILogger logger)
    {
        var db = services.GetRequiredService<AppDbContext>();
        if (await db.Users.AnyAsync(u => u.Email == TeacherEmail)) return;

        var users = services.GetRequiredService<UserManager<AppUser>>();
        var storage = services.GetRequiredService<FileStorage>();
        var now = DateTime.UtcNow;

        async Task<string> FreeCode(string preferred) =>
            await db.Classrooms.AnyAsync(c => c.JoinCode == preferred) ? JoinCodeGenerator.Create() : preferred;

        async Task<AppUser> CreateUser(string email, string fullName, string role)
        {
            var user = new AppUser { UserName = email, Email = email, FullName = fullName, EmailConfirmed = true };
            var result = await users.CreateAsync(user, Password);
            if (!result.Succeeded)
                throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
            await users.AddToRoleAsync(user, role);
            return user;
        }

        var teacher = await CreateUser(TeacherEmail, "Ayşe Yılmaz", Roles.Teacher);
        var teacher2 = await CreateUser("ogretmen2@odevtakip.demo", "Mehmet Kaya", Roles.Teacher);
        var can = await CreateUser(StudentEmail, "Can Demir", Roles.Student);
        var elif = await CreateUser("elif@odevtakip.demo", "Elif Şahin", Roles.Student);
        var mert = await CreateUser("mert@odevtakip.demo", "Mert Arslan", Roles.Student);
        var zeynep = await CreateUser("zeynep@odevtakip.demo", "Zeynep Koç", Roles.Student);

        var math = new Classroom
        {
            Name = "10-A Matematik",
            Description = "2026-2027 güz dönemi matematik dersi",
            JoinCode = await FreeCode("MAT24A"),
            TeacherId = teacher.Id,
            CreatedAt = now.AddDays(-20),
        };
        var physics = new Classroom
        {
            Name = "10-A Fizik",
            Description = "Laboratuvar raporları ve ödevler",
            JoinCode = await FreeCode("FZK24A"),
            TeacherId = teacher.Id,
            CreatedAt = now.AddDays(-18),
        };
        var chemistry = new Classroom
        {
            Name = "11-B Kimya",
            JoinCode = await FreeCode("KMY24B"),
            TeacherId = teacher2.Id,
            CreatedAt = now.AddDays(-15),
        };
        db.Classrooms.AddRange(math, physics, chemistry);
        await db.SaveChangesAsync();

        foreach (var s in new[] { can, elif, mert, zeynep })
            db.ClassMemberships.Add(new ClassMembership { ClassroomId = math.Id, StudentId = s.Id, JoinedAt = now.AddDays(-19) });
        foreach (var s in new[] { can, elif, mert })
            db.ClassMemberships.Add(new ClassMembership { ClassroomId = physics.Id, StudentId = s.Id, JoinedAt = now.AddDays(-17) });
        db.ClassMemberships.Add(new ClassMembership { ClassroomId = chemistry.Id, StudentId = zeynep.Id, JoinedAt = now.AddDays(-14) });

        static byte[] Text(string s) => Encoding.UTF8.GetBytes(s);

        // 1) Süresi dolmuş, notlanmış ödev
        var derivative = new Assignment
        {
            ClassroomId = math.Id,
            Title = "Türev konu tekrarı",
            Description = "Ders kitabı sayfa 45-50 arasındaki soruları çözün.\nÇözümlerinizi PDF ya da fotoğraf olarak yükleyin.",
            DueAt = now.AddDays(-3),
            CreatedAt = now.AddDays(-10),
            ReminderSentAt = now.AddDays(-4),
        };
        // 2) Son tarihi yaklaşan (24 saatten az) ödev — hatırlatma e-postası açılışta konsola düşer
        var reading = new Assignment
        {
            ClassroomId = math.Id,
            Title = "Fonksiyonlar çalışma kâğıdı",
            Description = "Ekteki çalışma kâğıdını doldurup yükleyin.",
            DueAt = now.AddHours(20),
            CreatedAt = now.AddDays(-4),
            AttachmentFileName = "fonksiyonlar-calisma-kagidi.txt",
            AttachmentStoredName = await storage.SaveBytesAsync("fonksiyonlar.txt", Text(
                "FONKSİYONLAR ÇALIŞMA KÂĞIDI\n\n1) f(x) = 2x + 3 için f(4) kaçtır?\n2) f(x) = x² - 1 fonksiyonunun grafiğini çiziniz.\n3) f(g(x)) bileşkesini bulunuz: f(x)=x+1, g(x)=3x\n")),
        };
        // 3) Daha ileri tarihli ödev
        var project = new Assignment
        {
            ClassroomId = math.Id,
            Title = "Dönem projesi raporu",
            Description = "Seçtiğiniz bir günlük hayat problemini matematiksel olarak modelleyin. En az 3 sayfa.",
            DueAt = now.AddDays(10),
            CreatedAt = now.AddDays(-1),
        };
        // 4) Fizik: yaklaşan laboratuvar raporu
        var lab = new Assignment
        {
            ClassroomId = physics.Id,
            Title = "Sarkaç deneyi laboratuvar raporu",
            Description = "Deneyde ölçtüğünüz periyotları tablo halinde verin ve g değerini hesaplayın.",
            DueAt = now.AddDays(2),
            CreatedAt = now.AddDays(-2),
        };
        // 5) Kimya: başka öğretmenin ödevi (yetki ayrımını göstermek için)
        var chem = new Assignment
        {
            ClassroomId = chemistry.Id,
            Title = "Periyodik tablo özeti",
            DueAt = now.AddDays(5),
            CreatedAt = now.AddDays(-1),
        };
        db.Assignments.AddRange(derivative, reading, project, lab, chem);
        await db.SaveChangesAsync();

        async Task<Submission> Submit(Assignment a, AppUser student, string fileName, string content, DateTime at, string? note = null)
        {
            var s = new Submission
            {
                AssignmentId = a.Id,
                StudentId = student.Id,
                FileName = fileName,
                StoredName = await storage.SaveBytesAsync(fileName, Text(content)),
                Note = note,
                SubmittedAt = at,
            };
            db.Submissions.Add(s);
            return s;
        }

        var canDerivative = await Submit(derivative, can, "turev-cozumleri.txt", "Can Demir - Türev çözümleri\n1) 6x\n2) 2x + 3\n...", now.AddDays(-4), "4. soruda zorlandım.");
        canDerivative.Grade = 85;
        canDerivative.Feedback = "Güzel çalışma. 4. soruda zincir kuralını unutmuşsun, tekrar et.";
        canDerivative.GradedAt = now.AddDays(-2);

        var elifDerivative = await Submit(derivative, elif, "elif-turev.txt", "Elif Şahin - Türev ödevi", now.AddDays(-3).AddHours(5));
        elifDerivative.Grade = 70;
        elifDerivative.Feedback = "Geç teslim edildi. Çözümler doğru ama adımları daha açık yaz.";
        elifDerivative.GradedAt = now.AddDays(-1);

        await Submit(derivative, zeynep, "zeynep-turev.txt", "Zeynep Koç - Türev ödevi", now.AddDays(-5));
        await Submit(reading, elif, "elif-fonksiyonlar.txt", "Elif Şahin - Fonksiyonlar çalışma kâğıdı cevapları", now.AddHours(-6));
        await Submit(lab, mert, "sarkac-raporu.txt", "Mert Arslan - Sarkaç deneyi raporu", now.AddHours(-3));

        db.Comments.AddRange(
            new Comment { AssignmentId = reading.Id, AuthorId = can.Id, Content = "Hocam 3. soruda bileşkeyi f(g(x)) mi g(f(x)) mi alacağız?", CreatedAt = now.AddDays(-2) },
            new Comment { AssignmentId = reading.Id, AuthorId = teacher.Id, Content = "f(g(x)) olacak Can, soruda yazdığı gibi. Önce g'yi uygula.", CreatedAt = now.AddDays(-2).AddHours(1) },
            new Comment { AssignmentId = reading.Id, AuthorId = mert.Id, Content = "Teşekkürler hocam, ben de aynı şeyi soracaktım.", CreatedAt = now.AddDays(-1) },
            new Comment { AssignmentId = project.Id, AuthorId = teacher.Id, Content = "Konu seçiminizi bu hafta içinde buraya yazarsanız onaylayayım.", CreatedAt = now.AddHours(-20) });

        await db.SaveChangesAsync();
        logger.LogInformation("Demo verileri yüklendi. Öğretmen: {Teacher} / Öğrenci: {Student} (şifre: {Password})",
            TeacherEmail, StudentEmail, Password);
    }
}
