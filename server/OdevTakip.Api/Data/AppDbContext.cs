using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace OdevTakip.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<AppUser>(options)
{
    public DbSet<Classroom> Classrooms => Set<Classroom>();
    public DbSet<ClassMembership> ClassMemberships => Set<ClassMembership>();
    public DbSet<Assignment> Assignments => Set<Assignment>();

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
    }
}
