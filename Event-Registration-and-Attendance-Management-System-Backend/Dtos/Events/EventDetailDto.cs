using SEvent.Entities;

namespace SEvent.Dtos.Events;

/// <summary>Response của <c>GET /events/{id}</c>, <c>POST /events</c>, <c>PUT /events/{id}</c>, <c>POST /events/{id}/status</c>.</summary>
public sealed record EventDetailDto(
    int Id,
    string Name,
    string? Description,
    EventStatus Status,
    int CategoryId,
    string CategoryName,
    EventOrganiserDto Organiser,
    DateTimeOffset StartAt,
    DateTimeOffset EndAt,
    DateTimeOffset RegistrationDeadline,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    IReadOnlyList<EventSessionDto> Sessions);
