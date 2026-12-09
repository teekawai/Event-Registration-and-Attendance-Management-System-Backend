using Microsoft.EntityFrameworkCore;
using SEvent.Entities;

namespace SEvent.Models;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    /// <summary>Mặc định cho cột thời gian: giờ UTC của DB server (A5).</summary>
    public const string UtcNowSql = "SYSUTCDATETIME()";

    public DbSet<User> Users => Set<User>();

    public DbSet<UserRole> UserRoles => Set<UserRole>();

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Venue> Venues => Set<Venue>();

    public DbSet<Event> Events => Set<Event>();

    public DbSet<EventStatusHistory> EventStatusHistory => Set<EventStatusHistory>();

    public DbSet<Session> Sessions => Set<Session>();

    public DbSet<EventStaff> EventStaff => Set<EventStaff>();

    public DbSet<SessionSpeaker> SessionSpeakers => Set<SessionSpeaker>();

    public DbSet<Registration> Registrations => Set<Registration>();

    public DbSet<RegistrationStatusHistory> RegistrationStatusHistory => Set<RegistrationStatusHistory>();

    public DbSet<Feedback> Feedbacks => Set<Feedback>();

    public DbSet<Certificate> Certificates => Set<Certificate>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        ArgumentNullException.ThrowIfNull(configurationBuilder);

        // Enum lưu dạng chuỗi ASCII (CONTRIBUTING mục 4)
        configurationBuilder.Properties<Role>().HaveConversion<string>().HaveMaxLength(20).AreUnicode(false);
        configurationBuilder.Properties<EventStatus>().HaveConversion<string>().HaveMaxLength(30).AreUnicode(false);
        configurationBuilder.Properties<RegistrationStatus>().HaveConversion<string>().HaveMaxLength(20).AreUnicode(false);
        configurationBuilder.Properties<RegistrationSource>().HaveConversion<string>().HaveMaxLength(10).AreUnicode(false);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
