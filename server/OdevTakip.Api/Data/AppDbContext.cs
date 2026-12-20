using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace OdevTakip.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<AppUser>(options)
{
    public DbSet<Classroom> Classrooms => Set<Classroom>();
    public DbSet<ClassMembership> ClassMemberships => Set<ClassMembership>();
    public DbSet<Assignment> Assignments => Set<Assignment>();
    public DbSet<Submission> Submissions => Set<Submission>();
    public DbSet<Comment> Comments => Set<Comment>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // SQLite tarih okurken saat dilimini kaybeder; tüm tarihleri UTC olarak işaretle
        // ki JSON'a "Z" ekiyle yazılsın ve tarayıcı yerel saate doğru çevirsin.
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<AppUser>(e =>
        {
            e.Property(u => u.FullName).HasMaxLength(100);
        });

        builder.Entity<Classroom>(e =>
        {
            e.Property(c => c.Name).HasMaxLength(100).IsRequired();
            e.Property(c => c.Description).HasMaxLength(500);
            e.Property(c => c.JoinCode).HasMaxLength(10).IsRequired();
            e.HasIndex(c => c.JoinCode).IsUnique();
            e.HasOne(c => c.Teacher).WithMany().HasForeignKey(c => c.TeacherId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ClassMembership>(e =>
        {
            e.HasKey(m => new { m.ClassroomId, m.StudentId });
            e.HasOne(m => m.Classroom).WithMany(c => c.Members).HasForeignKey(m => m.ClassroomId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(m => m.Student).WithMany().HasForeignKey(m => m.StudentId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Assignment>(e =>
        {
            e.Property(a => a.Title).HasMaxLength(200).IsRequired();
            e.Property(a => a.Description).HasMaxLength(5000);
            e.Property(a => a.AttachmentStoredName).HasMaxLength(100);
            e.Property(a => a.AttachmentFileName).HasMaxLength(255);
            e.HasIndex(a => new { a.ClassroomId, a.DueAt });
            e.HasOne(a => a.Classroom).WithMany(c => c.Assignments).HasForeignKey(a => a.ClassroomId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Submission>(e =>
        {
            e.Property(s => s.StoredName).HasMaxLength(100).IsRequired();
            e.Property(s => s.FileName).HasMaxLength(255).IsRequired();
            e.Property(s => s.Note).HasMaxLength(1000);
            e.Property(s => s.Feedback).HasMaxLength(2000);
            // Her öğrencinin bir ödeve tek teslimi olur; yeniden teslim mevcut kaydı günceller.
            e.HasIndex(s => new { s.AssignmentId, s.StudentId }).IsUnique();
            e.HasOne(s => s.Assignment).WithMany(a => a.Submissions).HasForeignKey(s => s.AssignmentId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(s => s.Student).WithMany().HasForeignKey(s => s.StudentId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Comment>(e =>
        {
            e.Property(c => c.Content).HasMaxLength(2000).IsRequired();
            e.HasIndex(c => new { c.AssignmentId, c.CreatedAt });
            e.HasOne(c => c.Assignment).WithMany(a => a.Comments).HasForeignKey(c => c.AssignmentId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(c => c.Author).WithMany().HasForeignKey(c => c.AuthorId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
