using SEvent.Common.Paging;
using SEvent.Dtos.Venues;

namespace SEvent.Services.Venues;

/// <summary>FR-AD-05 Quản lý địa điểm (#11–#15).</summary>
public interface IVenueService
{
    Task<PagedResult<VenueDto>> ListAsync(VenueQuery query, CancellationToken ct);

    Task<VenueDto> GetAsync(int id, CancellationToken ct);

    Task<VenueDto> CreateAsync(VenueRequest request, CancellationToken ct);

    Task<VenueDto> UpdateAsync(int id, VenueRequest request, CancellationToken ct);

    Task DeleteAsync(int id, CancellationToken ct);
}
