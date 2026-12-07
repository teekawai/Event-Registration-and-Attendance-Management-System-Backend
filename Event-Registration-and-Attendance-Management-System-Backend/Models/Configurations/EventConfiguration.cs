using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SEvent.Entities;

namespace SEvent.Models.Configurations;

public class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.ToTable("events", t =>
        {
            t.HasCheckConstraint("ck_events_status",
                "status IN ('Draft','Published','RegistrationClosed','Completed','Cancelled')");
            t.HasCheckConstraint("ck_events_dates", "end_at > start_at");
            t.HasCheckConstraint("ck_events_deadline", "registration_deadline <= start_at");
        });

        builder.Property(e => e.Name).HasMaxLength(200);
        builder.Property(e => e.Status).HasDefaultValue(EventStatus.Draft).HasSentinel(EventStatus.Draft);
        builder.Property(e => e.CreatedAt).HasDefaultValueSql(AppDbContext.UtcNowSql);
        builder.Property(e => e.UpdatedAt).HasDefaultValueSql(AppDbContext.UtcNowSql);

        builder.HasOne(e => e.Category).WithMany()
            .HasForeignKey(e => e.CategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.Organiser).WithMany()
            .HasForeignKey(e => e.OrganiserId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => new { e.Status, e.StartAt });
        builder.HasIndex(e => e.CategoryId);
        builder.HasIndex(e => e.OrganiserId);
    }
}
