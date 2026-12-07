using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SEvent.Entities;

namespace SEvent.Models.Configurations;

public class FeedbackConfiguration : IEntityTypeConfiguration<Feedback>
{
    public void Configure(EntityTypeBuilder<Feedback> builder)
    {
        builder.ToTable("feedbacks", t => t.HasCheckConstraint("ck_feedbacks_rating", "rating BETWEEN 1 AND 5"));
        builder.Property(f => f.Comment).HasMaxLength(1000);
        builder.Property(f => f.CreatedAt).HasDefaultValueSql(AppDbContext.UtcNowSql);

        // BR-31: mỗi lượt đăng ký tối đa 1 đánh giá
        builder.HasOne(f => f.Registration).WithOne(r => r.Feedback)
            .HasForeignKey<Feedback>(f => f.RegistrationId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(f => f.RegistrationId).IsUnique();
    }
}
