using SEvent.Entities;

namespace SEvent.Dtos.Events;

/// <summary>Một dòng trong <c>GET /events</c>. <see cref="AvailableSeats"/> = tổng chỗ còn của các phiên.</summary>
public sealed record EventListItemDto(
    int Id,
    string Name,
    EventStatus Status,
    int CategoryId,
    string CategoryName,
    int OrganiserId,
    string OrganiserName,
    string? Organization,
    DateTimeOffset StartAt,
    DateTimeOffset EndAt,
    DateTimeOffset RegistrationDeadline,
    int SessionCount,
    int AvailableSeats,
    DateTimeOffset CreatedAt);
