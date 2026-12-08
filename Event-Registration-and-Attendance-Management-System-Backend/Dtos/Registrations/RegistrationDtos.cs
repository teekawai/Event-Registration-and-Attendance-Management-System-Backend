using SEvent.Common.Paging;
using SEvent.Entities;

namespace SEvent.Dtos.Registrations;

/// <summary>Kết quả đăng ký (#35) và hủy (#37). <c>WaitlistPosition</c> chỉ có khi <c>Waitlisted</c> (BR-24).</summary>
public sealed record RegistrationResultDto(
    int Id,
    string Code,
    int SessionId,
    RegistrationStatus Status,
    int? WaitlistPosition,
    DateTimeOffset RegisteredAt);

/// <summary>Query #36 Đăng ký của tôi (FR-PA-06). Sắp xếp: <c>registeredAt</c>, <c>sessionStartAt</c>.</summary>
public sealed class MyRegistrationQuery : PagedRequest
{
    public RegistrationStatus? Status { get; set; }

    public int? EventId { get; set; }
}

/// <summary>Một dòng trong #36 Đăng ký của tôi.</summary>
public sealed record MyRegistrationItemDto
{
    public int Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public RegistrationStatus Status { get; init; }
    public int? WaitlistPosition { get; init; }
    public DateTimeOffset RegisteredAt { get; init; }
    public DateTimeOffset? CheckInAt { get; init; }
    public int SessionId { get; init; }
    public string SessionTitle { get; init; } = string.Empty;
    public DateTimeOffset SessionStartAt { get; init; }
    public DateTimeOffset SessionEndAt { get; init; }
    public string VenueName { get; init; } = string.Empty;
    public int EventId { get; init; }
    public string EventName { get; init; } = string.Empty;
    public EventStatus EventStatus { get; init; }
    public bool CanCancel { get; init; }
    public bool CanFeedback { get; init; }
}

/// <summary>Query #38 Danh sách đăng ký của phiên (FR-OR-06). <c>q</c> tìm theo tên, email, mã; sắp xếp <c>registeredAt</c>, <c>fullName</c>, <c>checkInAt</c>.</summary>
public sealed class SessionRegistrationQuery : PagedRequest
{
    public RegistrationStatus? Status { get; set; }
}

/// <summary>Một dòng trong #38.</summary>
public sealed record SessionRegistrationItemDto
{
    public int Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public int ParticipantId { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public RegistrationStatus Status { get; init; }
    public int? WaitlistPosition { get; init; }
    public RegistrationSource Source { get; init; }
    public DateTimeOffset RegisteredAt { get; init; }
    public DateTimeOffset? CheckInAt { get; init; }
}

/// <summary>#39 Chi tiết lượt đăng ký kèm lịch sử trạng thái, mới nhất trước (FR-OR-07).</summary>
public sealed record RegistrationDetailDto(
    int Id,
    string Code,
    RegistrationStatus Status,
    RegistrationSource Source,
    int? WaitlistPosition,
    DateTimeOffset RegisteredAt,
    DateTimeOffset? CheckInAt,
    RegistrationParticipantDto Participant,
    RegistrationSessionDto Session,
    RegistrationEventDto Event,
    IReadOnlyList<RegistrationHistoryDto> History);

public sealed record RegistrationParticipantDto(int Id, string FullName, string Email, string? Phone);

public sealed record RegistrationSessionDto(int Id, string Title, DateTimeOffset StartAt, DateTimeOffset EndAt, string VenueName);

public sealed record RegistrationEventDto(int Id, string Name, EventStatus Status);

/// <summary>Một dòng lịch sử (BR-27). <c>ChangedById</c> = <c>null</c> là hệ thống (BR-23).</summary>
public sealed record RegistrationHistoryDto(
    RegistrationStatus? FromStatus,
    RegistrationStatus ToStatus,
    DateTimeOffset ChangedAt,
    int? ChangedById,
    string? ChangedByName,
    string? Note);

/// <summary>Một dòng trong #40 Danh sách chờ (FR-OR-08), xếp theo <c>Position</c>.</summary>
public sealed record WaitlistItemDto(
    int Position,
    int Id,
    string Code,
    int ParticipantId,
    string FullName,
    string Email,
    DateTimeOffset RegisteredAt);
