using SEvent.Common.Paging;
using SEvent.Entities;

namespace SEvent.Dtos.Certificates;

/// <summary>#46 Tham số lọc (FR-OR-10). <c>q</c> tìm theo họ tên hoặc email; sắp xếp được theo <c>fullName</c> (mặc định).</summary>
public class EligibilityQuery : PagedRequest
{
    /// <summary>Bỏ trống = tất cả.</summary>
    public bool? Eligible { get; set; }
}

/// <summary>1 người trong danh sách xét (BR-34). <see cref="AttendedSessions"/> = số lượt <c>Attended</c> trong sự kiện.</summary>
public sealed record EligibilityItemDto
{
    public int ParticipantId { get; init; }

    public string FullName { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public int AttendedSessions { get; init; }

    public bool Eligible { get; init; }

    public int? CertificateId { get; init; }

    public DateTimeOffset? IssuedAt { get; init; }
}

/// <summary>
/// #46 Danh sách xét có phân trang (api-contract.md mục 1.5) kèm số đếm của cả sự kiện (không theo bộ lọc).
/// Sự kiện chưa <c>Completed</c> thì mọi dòng <c>eligible = false</c> (FR-OR-10 2a).
/// </summary>
public sealed record EligibilityDto(
    int EventId,
    EventStatus EventStatus,
    int EligibleCount,
    int IssuedCount,
    IReadOnlyList<EligibilityItemDto> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);

/// <summary>#47 Số chứng nhận vừa cấp (BR-35).</summary>
public sealed record IssueCertificatesResult(int Issued);

/// <summary>1 dòng của #48.</summary>
public sealed record MyCertificateDto(int Id, string Number, int EventId, string EventName, string Organization, DateTimeOffset IssuedAt);

/// <summary>#49 Nội dung trang in chứng nhận (BR-36). FE hiển thị câu "đã tham gia sự kiện".</summary>
public sealed record CertificateDetailDto(
    int Id,
    string Number,
    string ParticipantName,
    int EventId,
    string EventName,
    string Organization,
    DateTimeOffset EventStartAt,
    DateTimeOffset EventEndAt,
    DateTimeOffset IssuedAt);
