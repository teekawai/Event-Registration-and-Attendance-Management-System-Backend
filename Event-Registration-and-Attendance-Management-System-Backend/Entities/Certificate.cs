namespace SEvent.Entities;

/// <summary>Tối đa 1 chứng nhận / người / sự kiện.</summary>
public class Certificate
{
    public int Id { get; set; }

    public int EventId { get; set; }

    public int ParticipantId { get; set; }

    public DateTimeOffset IssuedAt { get; set; }

    public Event Event { get; set; } = null!;

    public User Participant { get; set; } = null!;
}
