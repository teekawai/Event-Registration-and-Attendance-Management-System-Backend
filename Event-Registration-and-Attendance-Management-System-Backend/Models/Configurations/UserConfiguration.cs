using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SEvent.Entities;

namespace SEvent.Models.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        builder.Property(u => u.Email).HasMaxLength(255);
        builder.HasIndex(u => u.Email).IsUnique(); // BR-01: email duy nhất toàn hệ thống
        // A4: NULL = chưa kích hoạt
        builder.Property(u => u.PasswordHash).HasMaxLength(255).IsUnicode(false);
        builder.Property(u => u.ActivationCodeHash).HasMaxLength(100).IsUnicode(false);
        builder.Property(u => u.FullName).HasMaxLength(100);
        builder.Property(u => u.Phone).HasMaxLength(20).IsUnicode(false);
        builder.Property(u => u.Organization).HasMaxLength(200);
        builder.Property(u => u.CreatedAt).HasDefaultValueSql(AppDbContext.UtcNowSql);
        builder.Ignore(u => u.IsActivated);
    }
}
