namespace SEvent.Entities;

/// <summary>BR-27: mỗi lần đổi trạng thái lượt đăng ký 1 dòng, kể cả lúc tạo (FromStatus = null).</summary>
public class RegistrationStatusHistory
{
    public int Id { get; set; }

    public int RegistrationId { get; set; }

    public RegistrationStatus? FromStatus { get; set; }

    public RegistrationStatus ToStatus { get; set; }

    /// <summary>null = hệ thống (ví dụ tự đẩy từ danh sách chờ).</summary>
    public int? ChangedById { get; set; }

    public DateTimeOffset ChangedAt { get; set; }

    public string? Note { get; set; }

    public Registration Registration { get; set; } = null!;

    public User? ChangedBy { get; set; }
}
