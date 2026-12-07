using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SEvent.Entities;

namespace SEvent.Models.Configurations;

public class RegistrationStatusHistoryConfiguration : IEntityTypeConfiguration<RegistrationStatusHistory>
{
    public void Configure(EntityTypeBuilder<RegistrationStatusHistory> builder)
    {
        builder.ToTable("registration_status_history");
        builder.Property(h => h.ChangedAt).HasDefaultValueSql(AppDbContext.UtcNowSql);
        builder.Property(h => h.Note).HasMaxLength(500);

        builder.HasOne(h => h.Registration).WithMany(r => r.StatusHistory)
            .HasForeignKey(h => h.RegistrationId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(h => h.ChangedBy).WithMany()
            .HasForeignKey(h => h.ChangedById).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(h => new { h.RegistrationId, h.ChangedAt });
        builder.HasIndex(h => h.ChangedById);
    }
}
