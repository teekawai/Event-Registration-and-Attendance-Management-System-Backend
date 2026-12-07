using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SEvent.Entities;

namespace SEvent.Models.Configurations;

public class VenueConfiguration : IEntityTypeConfiguration<Venue>
{
    public void Configure(EntityTypeBuilder<Venue> builder)
    {
        builder.ToTable("venues", t => t.HasCheckConstraint("ck_venues_capacity", "capacity > 0"));
        builder.Property(v => v.Name).HasMaxLength(150);
        builder.Property(v => v.Address).HasMaxLength(300);
        builder.Property(v => v.CreatedAt).HasDefaultValueSql(AppDbContext.UtcNowSql);
        builder.Property(v => v.UpdatedAt).HasDefaultValueSql(AppDbContext.UtcNowSql);

        // BR-40: tên duy nhất trong các bản ghi chưa xóa
        builder.HasIndex(v => v.Name).IsUnique().HasFilter("is_deleted = 0");
    }
}
