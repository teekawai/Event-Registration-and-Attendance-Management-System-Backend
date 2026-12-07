namespace SEvent.Entities;

public class User
{
    public int Id { get; set; }

    /// <summary>Duy nhất toàn hệ thống (A1).</summary>
    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>Organiser: người đại diện đơn vị.</summary>
    public string FullName { get; set; } = string.Empty;

    public string? Phone { get; set; }

    /// <summary>Organiser: CLB/khoa/công ty; Speaker: nơi công tác.</summary>
    public string? Organization { get; set; }

    public Role Role { get; set; }

    /// <summary>BR-07: Organiser đã tạo và quản lý tài khoản Staff/Speaker này; null với role khác.</summary>
    public int? ManagedById { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public User? ManagedBy { get; set; }
}
