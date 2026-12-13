using SEvent.Common.Errors;
using SEvent.Common.Paging;
using SEvent.Dtos.Venues;
using SEvent.Entities;
using SEvent.Repositories.Venues;

namespace SEvent.Services.Venues;

public sealed class VenueService(IVenueRepository venues, TimeProvider time) : IVenueService
{
    public Task<PagedResult<VenueDto>> ListAsync(VenueQuery query, CancellationToken ct) => venues.ListAsync(query, ct);

    public async Task<VenueDto> GetAsync(int id, CancellationToken ct) =>
        await venues.GetDtoAsync(id, ct) ?? throw NotFound();

    public async Task<VenueDto> CreateAsync(VenueRequest request, CancellationToken ct)
    {
        var name = request.Name!.Trim();
        await EnsureNameFreeAsync(name, null, ct);

        var now = time.GetUtcNow();
        var venue = new Venue
        {
            Name = name,
            Address = request.Address!.Trim(),
            Capacity = request.Capacity!.Value,
            CreatedAt = now,
            UpdatedAt = now,
        };
        await venues.AddAsync(venue, ct);
        return new VenueDto(venue.Id, venue.Name, venue.Address, venue.Capacity);
    }

    public async Task<VenueDto> UpdateAsync(int id, VenueRequest request, CancellationToken ct)
    {
        var venue = await venues.FindAsync(id, ct) ?? throw NotFound();
        var name = request.Name!.Trim();
        await EnsureNameFreeAsync(name, id, ct);

        var now = time.GetUtcNow();
        var capacity = request.Capacity!.Value;

        // FR-AD-05 2b, BR-19: không giảm sức chứa xuống dưới capacity của phiên chưa kết thúc (sắp hoặc đang diễn ra) dùng địa điểm
        if (capacity < venue.Capacity
            && await venues.MaxUnfinishedSessionCapacityAsync(id, now, ct) is { } needed
            && capacity < needed)
        {
            throw AppException.Conflict(
                $"Không thể giảm sức chứa xuống {capacity}: có phiên sắp hoặc đang diễn ra tại địa điểm này cần {needed} chỗ.", "capacity");
        }

        venue.Name = name;
        venue.Address = request.Address!.Trim();
        venue.Capacity = capacity;
        venue.UpdatedAt = now;
        await venues.SaveChangesAsync(ct);
        return new VenueDto(venue.Id, venue.Name, venue.Address, venue.Capacity);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var venue = await venues.FindAsync(id, ct) ?? throw NotFound();

        // BR-41: không xóa địa điểm đang dùng bởi sự kiện chưa Completed/Cancelled
        if (await venues.IsInUseAsync(id, ct))
        {
            throw AppException.Conflict("Địa điểm đang được sử dụng.");
        }

        // BR-41: xóa mềm, phiên cũ vẫn hiển thị đúng tên địa điểm
        venue.IsDeleted = true;
        venue.UpdatedAt = time.GetUtcNow();
        await venues.SaveChangesAsync(ct);
    }

    // BR-40: tên duy nhất trong bản ghi chưa xóa, không phân biệt hoa thường
    private async Task EnsureNameFreeAsync(string name, int? exceptId, CancellationToken ct)
    {
        if (await venues.NameExistsAsync(name, exceptId, ct))
        {
            throw AppException.Conflict("Tên địa điểm đã tồn tại.", "name");
        }
    }

    private static AppException NotFound() => AppException.NotFound("Không tìm thấy địa điểm.");
}
