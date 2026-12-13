using SEvent.Common.Paging;
using SEvent.Dtos.Venues;
using SEvent.Entities;

namespace SEvent.Repositories.Venues;

public interface IVenueRepository
{
    /// <summary>Địa điểm chưa xóa, lọc/sắp xếp/phân trang theo NFR-07.</summary>
    Task<PagedResult<VenueDto>> ListAsync(VenueQuery query, CancellationToken ct);

    Task<VenueDto?> GetDtoAsync(int id, CancellationToken ct);

    /// <summary>Địa điểm chưa xóa (có theo dõi để sửa).</summary>
    Task<Venue?> FindAsync(int id, CancellationToken ct);

    /// <summary>BR-40: đã có địa điểm chưa xóa trùng tên (không phân biệt hoa thường), bỏ qua <paramref name="exceptId"/>.</summary>
    Task<bool> NameExistsAsync(string name, int? exceptId, CancellationToken ct);

    /// <summary>
    /// FR-AD-05 2b, BR-19: sức chứa lớn nhất của các phiên chưa kết thúc (sắp hoặc đang diễn ra, <c>EndAt</c> sau <paramref name="now"/>) dùng địa điểm,
    /// thuộc sự kiện chưa <c>Cancelled</c>; không có thì <c>null</c>.
    /// </summary>
    Task<int?> MaxUnfinishedSessionCapacityAsync(int id, DateTimeOffset now, CancellationToken ct);

    /// <summary>BR-41: có phiên thuộc sự kiện chưa <c>Completed</c>/<c>Cancelled</c> dùng địa điểm này.</summary>
    Task<bool> IsInUseAsync(int id, CancellationToken ct);

    Task AddAsync(Venue venue, CancellationToken ct);

    Task SaveChangesAsync(CancellationToken ct);
}
