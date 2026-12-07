using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SEvent.Entities;

namespace SEvent.Models.Configurations;

public class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.ToTable("sessions", t =>
        {
            t.HasCheckConstraint("ck_sessions_capacity", "capacity > 0");
            t.HasCheckConstraint("ck_sessions_time", "end_at > start_at");
        });

        builder.Property(s => s.Title).HasMaxLength(200);
        builder.Property(s => s.CreatedAt).HasDefaultValueSql(AppDbContext.UtcNowSql);
        builder.Property(s => s.UpdatedAt).HasDefaultValueSql(AppDbContext.UtcNowSql);

        // BR-13: xóa sự kiện Draft thì xóa kèm phiên
        builder.HasOne(s => s.Event).WithMany(e => e.Sessions)
            .HasForeignKey(s => s.EventId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(s => s.Venue).WithMany()
            .HasForeignKey(s => s.VenueId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(s => new { s.EventId, s.StartAt });
        builder.HasIndex(s => new { s.VenueId, s.StartAt });
    }
}
