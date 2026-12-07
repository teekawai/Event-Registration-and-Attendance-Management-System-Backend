namespace SEvent.Entities;

public class Registration
{
    public int Id { get; set; }

    /// <summary>BR-26: mã check-in ngẫu nhiên, duy nhất toàn hệ thống.</summary>
    public string Code { get; set; } = string.Empty;

    public int SessionId { get; set; }

    public int ParticipantId { get; set; }

    public RegistrationStatus Status { get; set; }

    public RegistrationSource Source { get; set; } = RegistrationSource.Web;

    /// <summary>Thứ tự danh sách chờ.</summary>
    public DateTimeOffset RegisteredAt { get; set; }

    public DateTimeOffset? CheckInAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public Session Session { get; set; } = null!;

    public User Participant { get; set; } = null!;

    public ICollection<RegistrationStatusHistory> StatusHistory { get; } = [];

    public Feedback? Feedback { get; set; }
}
