namespace SEvent.Entities;

public class User
{
    public int Id { get; set; }

    /// <summary>Duy nhất toàn hệ thống, chữ thường (BR-01).</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>BCrypt (BR-05). <c>null</c> = tài khoản chưa kích hoạt, kích hoạt bằng Đăng ký (A4).</summary>
    public string? PasswordHash { get; set; }

    /// <summary>Organiser: người đại diện nhà tổ chức.</summary>
    public string FullName { get; set; } = string.Empty;

    public string? Phone { get; set; }

    /// <summary>Organiser: tên nhà tổ chức; Speaker: nơi công tác.</summary>
    public string? Organization { get; set; }

    /// <summary>BR-08: hash BCrypt của mã kích hoạt; chỉ có khi tài khoản chưa kích hoạt, xóa sau khi kích hoạt.</summary>
    public string? ActivationCodeHash { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>A1: 1 hoặc nhiều role. Admin/Organiser chỉ có đúng role đó; tài khoản cá nhân luôn có Participant.</summary>
    public ICollection<UserRole> Roles { get; } = [];

    public bool IsActivated => PasswordHash is not null;
}
