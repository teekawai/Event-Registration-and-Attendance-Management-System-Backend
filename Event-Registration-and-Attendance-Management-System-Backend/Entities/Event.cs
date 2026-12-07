namespace SEvent.Entities;

public class Event
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int CategoryId { get; set; }

    public int OrganiserId { get; set; }

    public DateTimeOffset StartAt { get; set; }

    public DateTimeOffset EndAt { get; set; }

    public DateTimeOffset RegistrationDeadline { get; set; }

    public EventStatus Status { get; set; } = EventStatus.Draft;

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public Category Category { get; set; } = null!;

    public User Organiser { get; set; } = null!;

    public ICollection<Session> Sessions { get; } = [];

    public ICollection<EventStaff> Staff { get; } = [];

    public ICollection<EventStatusHistory> StatusHistory { get; } = [];
}
