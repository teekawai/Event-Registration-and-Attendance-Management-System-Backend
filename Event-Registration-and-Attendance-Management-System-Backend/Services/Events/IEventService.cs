using SEvent.Common.Paging;
using SEvent.Dtos.Events;

namespace SEvent.Services.Events;

public interface IEventService
{
    Task<PagedResult<EventListItemDto>> ListAsync(EventQuery query, CancellationToken ct);

    Task<EventDetailDto> GetAsync(int id, CancellationToken ct);

    Task<EventDetailDto> CreateAsync(CreateEventRequest request, CancellationToken ct);

    Task<EventDetailDto> UpdateAsync(int id, UpdateEventRequest request, CancellationToken ct);

    Task DeleteAsync(int id, CancellationToken ct);

    Task<EventDetailDto> ChangeStatusAsync(int id, ChangeEventStatusRequest request, CancellationToken ct);

    Task<IReadOnlyList<EventStatusHistoryDto>> GetStatusHistoryAsync(int id, CancellationToken ct);
}
