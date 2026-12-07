namespace SEvent.Entities;

public class Session
{
    public int Id { get; set; }

    public int EventId { get; set; }

    public string Title { get; set; } = string.Empty;

    public int VenueId { get; set; }

    public DateTimeOffset StartAt { get; set; }

    public DateTimeOffset EndAt { get; set; }

    public int Capacity { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public Event Event { get; set; } = null!;

    public Venue Venue { get; set; } = null!;

    public ICollection<SessionSpeaker> Speakers { get; } = [];

    public ICollection<Registration> Registrations { get; } = [];
}
