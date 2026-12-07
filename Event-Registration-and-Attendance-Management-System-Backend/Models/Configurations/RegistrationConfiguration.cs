using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SEvent.Entities;

namespace SEvent.Models.Configurations;

public class RegistrationConfiguration : IEntityTypeConfiguration<Registration>
{
    public void Configure(EntityTypeBuilder<Registration> builder)
    {
        builder.ToTable("registrations", t =>
        {
            t.HasCheckConstraint("ck_registrations_status",
                "status IN ('Confirmed','Waitlisted','Cancelled','Attended','Absent')");
            t.HasCheckConstraint("ck_registrations_source", "source IN ('Web','XmlImport')");
            t.HasCheckConstraint("ck_registrations_attended", "status <> 'Attended' OR check_in_at IS NOT NULL");
        });

        // BR-26: mã duy nhất toàn hệ thống
        builder.Property(r => r.Code).HasMaxLength(10).IsUnicode(false);
        builder.HasIndex(r => r.Code).IsUnique();

        builder.Property(r => r.Source).HasDefaultValue(RegistrationSource.Web).HasSentinel(RegistrationSource.Web);
        builder.Property(r => r.RegisteredAt).HasDefaultValueSql(AppDbContext.UtcNowSql);
        builder.Property(r => r.UpdatedAt).HasDefaultValueSql(AppDbContext.UtcNowSql);

        builder.HasOne(r => r.Session).WithMany(s => s.Registrations)
            .HasForeignKey(r => r.SessionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(r => r.Participant).WithMany()
            .HasForeignKey(r => r.ParticipantId).OnDelete(DeleteBehavior.Restrict);

        // Mỗi người chỉ 1 lượt còn hiệu lực trên 1 phiên; hủy rồi đăng ký lại được
        builder.HasIndex(r => new { r.SessionId, r.ParticipantId })
            .IsUnique().HasFilter("status <> 'Cancelled'")
            .HasDatabaseName("ux_registrations_active");
        builder.HasIndex(r => new { r.SessionId, r.Status, r.RegisteredAt });
        builder.HasIndex(r => r.ParticipantId);
    }
}
