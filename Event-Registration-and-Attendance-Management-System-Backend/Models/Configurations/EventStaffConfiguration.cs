using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SEvent.Entities;

namespace SEvent.Models.Configurations;

public class EventStaffConfiguration : IEntityTypeConfiguration<EventStaff>
{
    public void Configure(EntityTypeBuilder<EventStaff> builder)
    {
        builder.ToTable("event_staff");
        builder.HasKey(es => new { es.EventId, es.UserId });

        builder.HasOne(es => es.Event).WithMany(e => e.Staff)
            .HasForeignKey(es => es.EventId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(es => es.User).WithMany()
            .HasForeignKey(es => es.UserId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(es => es.UserId);
    }
}
