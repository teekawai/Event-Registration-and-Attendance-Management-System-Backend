using SEvent.Common.Paging;
using SEvent.Entities;

namespace SEvent.Dtos.Events;

/// <summary>Tham số lọc cho <c>GET /events</c> (FR-PA-02, FR-AD-07). <c>q</c> tìm theo tên.</summary>
public class EventQuery : PagedRequest
{
    public int? CategoryId { get; set; }

    /// <summary>Chỉ Admin dùng được; role khác bị bỏ qua.</summary>
    public int? OrganiserId { get; set; }

    public EventStatus? Status { get; set; }

    /// <summary>Ngày theo giờ Việt Nam, lọc theo <c>startAt</c>, gồm cả 2 đầu.</summary>
    public DateOnly? From { get; set; }

    public DateOnly? To { get; set; }
}
