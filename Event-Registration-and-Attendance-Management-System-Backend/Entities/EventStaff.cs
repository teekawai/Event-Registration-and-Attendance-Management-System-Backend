namespace SEvent.Entities;

/// <summary>Staff được gán vào sự kiện. Khóa chính (EventId, UserId).</summary>
public class EventStaff
{
    public int EventId { get; set; }

    public int UserId { get; set; }

    public Event Event { get; set; } = null!;

    public User User { get; set; } = null!;
}
