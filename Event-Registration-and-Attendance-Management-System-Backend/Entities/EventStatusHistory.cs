namespace SEvent.Entities;

/// <summary>BR-14: mỗi lần đổi trạng thái sự kiện 1 dòng, kể cả lúc tạo (FromStatus = null).</summary>
public class EventStatusHistory
{
    public int Id { get; set; }

    public int EventId { get; set; }

    public EventStatus? FromStatus { get; set; }

    public EventStatus ToStatus { get; set; }

    public int ChangedById { get; set; }

    public DateTimeOffset ChangedAt { get; set; }

    public string? Note { get; set; }

    public Event Event { get; set; } = null!;

    public User ChangedBy { get; set; } = null!;
}
