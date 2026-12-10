namespace SEvent.Dtos.Events;

/// <summary>Phiên trong chi tiết sự kiện. <see cref="ConfirmedCount"/> gồm <c>Confirmed</c> + <c>Attended</c> (chỗ đã chiếm).</summary>
public sealed record EventSessionDto(
    int Id,
    string Title,
    DateTimeOffset StartAt,
    DateTimeOffset EndAt,
    int VenueId,
    string VenueName,
    int Capacity,
    int ConfirmedCount,
    int WaitlistCount,
    int AvailableSeats,
    IReadOnlyList<string> Speakers);
