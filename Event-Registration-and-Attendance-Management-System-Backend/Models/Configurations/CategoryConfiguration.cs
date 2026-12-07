using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SEvent.Entities;

namespace SEvent.Models.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("categories");
        builder.Property(c => c.Name).HasMaxLength(100);
        builder.Property(c => c.Description).HasMaxLength(500);
        builder.Property(c => c.CreatedAt).HasDefaultValueSql(AppDbContext.UtcNowSql);
        builder.Property(c => c.UpdatedAt).HasDefaultValueSql(AppDbContext.UtcNowSql);

        // BR-40: tên duy nhất trong các bản ghi chưa xóa; collation mặc định của SQL Server không phân biệt hoa thường
        builder.HasIndex(c => c.Name).IsUnique().HasFilter("is_deleted = 0");
    }
}
