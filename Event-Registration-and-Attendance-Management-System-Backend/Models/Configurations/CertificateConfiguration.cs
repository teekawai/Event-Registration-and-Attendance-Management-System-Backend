using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SEvent.Entities;

namespace SEvent.Models.Configurations;

public class CertificateConfiguration : IEntityTypeConfiguration<Certificate>
{
    public void Configure(EntityTypeBuilder<Certificate> builder)
    {
        builder.ToTable("certificates");
        builder.Property(c => c.IssuedAt).HasDefaultValueSql(AppDbContext.UtcNowSql);

        builder.HasOne(c => c.Event).WithMany()
            .HasForeignKey(c => c.EventId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(c => c.Participant).WithMany()
            .HasForeignKey(c => c.ParticipantId).OnDelete(DeleteBehavior.Restrict);

        // Tối đa 1 chứng nhận / người / sự kiện
        builder.HasIndex(c => new { c.EventId, c.ParticipantId }).IsUnique();
        builder.HasIndex(c => c.ParticipantId);
    }
}
