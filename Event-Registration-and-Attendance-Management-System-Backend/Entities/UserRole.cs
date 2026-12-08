namespace SEvent.Entities;

/// <summary>Một role của tài khoản (A1). Khóa chính (UserId, Role).</summary>
public class UserRole
{
    public int UserId { get; set; }

    public Role Role { get; set; }

    public User User { get; set; } = null!;
}
