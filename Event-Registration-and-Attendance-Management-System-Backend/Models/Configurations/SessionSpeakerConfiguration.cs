using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SEvent.Entities;

namespace SEvent.Models.Configurations;

public class SessionSpeakerConfiguration : IEntityTypeConfiguration<SessionSpeaker>
{
    public void Configure(EntityTypeBuilder<SessionSpeaker> builder)
    {
        builder.ToTable("session_speakers");
        builder.HasKey(ss => new { ss.SessionId, ss.UserId });

        builder.HasOne(ss => ss.Session).WithMany(s => s.Speakers)
            .HasForeignKey(ss => ss.SessionId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(ss => ss.User).WithMany()
            .HasForeignKey(ss => ss.UserId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(ss => ss.UserId);
    }
}
