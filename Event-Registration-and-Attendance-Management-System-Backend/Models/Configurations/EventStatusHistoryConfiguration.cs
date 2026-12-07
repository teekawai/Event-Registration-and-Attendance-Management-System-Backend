using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SEvent.Entities;

namespace SEvent.Models.Configurations;

public class EventStatusHistoryConfiguration : IEntityTypeConfiguration<EventStatusHistory>
{
    public void Configure(EntityTypeBuilder<EventStatusHistory> builder)
    {
        builder.ToTable("event_status_history");
        builder.Property(h => h.ChangedAt).HasDefaultValueSql(AppDbContext.UtcNowSql);
        builder.Property(h => h.Note).HasMaxLength(500);

        // BR-13: xóa sự kiện Draft thì xóa kèm lịch sử
        builder.HasOne(h => h.Event).WithMany(e => e.StatusHistory)
            .HasForeignKey(h => h.EventId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(h => h.ChangedBy).WithMany()
            .HasForeignKey(h => h.ChangedById).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(h => new { h.EventId, h.ChangedAt });
        builder.HasIndex(h => h.ChangedById);
    }
}
