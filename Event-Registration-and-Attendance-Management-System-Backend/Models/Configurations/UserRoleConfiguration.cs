using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SEvent.Entities;

namespace SEvent.Models.Configurations;

public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.ToTable("user_roles", t =>
            t.HasCheckConstraint("ck_user_roles_role", "role IN ('Admin','Organiser','Staff','Speaker','Participant')"));
        builder.HasKey(ur => new { ur.UserId, ur.Role });

        builder.HasOne(ur => ur.User).WithMany(u => u.Roles)
            .HasForeignKey(ur => ur.UserId).OnDelete(DeleteBehavior.Cascade);

        // FR-AD-01: lọc người dùng theo role
        builder.HasIndex(ur => ur.Role);
    }
}
