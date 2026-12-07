using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SEvent.Entities;

namespace SEvent.Models.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users", t =>
            t.HasCheckConstraint("ck_users_role", "role IN ('Admin','Organiser','Staff','Speaker','Participant')"));

        builder.Property(u => u.Email).HasMaxLength(255);
        builder.HasIndex(u => u.Email).IsUnique(); // A1: email duy nhất toàn hệ thống
        builder.Property(u => u.PasswordHash).HasMaxLength(255).IsUnicode(false);
        builder.Property(u => u.FullName).HasMaxLength(100);
        builder.Property(u => u.Phone).HasMaxLength(20).IsUnicode(false);
        builder.Property(u => u.Organization).HasMaxLength(200);
        builder.Property(u => u.CreatedAt).HasDefaultValueSql(AppDbContext.UtcNowSql);
        builder.HasIndex(u => u.Role);

        // BR-07: Staff/Speaker thuộc Organiser đã tạo. Không cascade (SQL Server cấm cascade tự tham chiếu).
        builder.HasOne(u => u.ManagedBy).WithMany()
            .HasForeignKey(u => u.ManagedById)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(u => u.ManagedById);
    }
}
