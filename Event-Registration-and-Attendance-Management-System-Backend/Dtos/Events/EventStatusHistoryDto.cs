using SEvent.Entities;

namespace SEvent.Dtos.Events;

/// <summary>Một dòng lịch sử trạng thái sự kiện (BR-14).</summary>
public sealed record EventStatusHistoryDto(
    int Id,
    EventStatus? FromStatus,
    EventStatus ToStatus,
    int ChangedById,
    string ChangedByName,
    DateTimeOffset ChangedAt,
    string? Note);
