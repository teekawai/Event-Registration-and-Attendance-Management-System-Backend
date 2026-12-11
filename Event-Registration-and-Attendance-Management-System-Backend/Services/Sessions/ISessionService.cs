using SEvent.Dtos.Events;
using SEvent.Dtos.Sessions;

namespace SEvent.Services.Sessions;

/// <summary>Quản lý phiên (FR-OR-03).</summary>
public interface ISessionService
{
    Task<IReadOnlyList<EventSessionDto>> ListAsync(int eventId, CancellationToken ct);

    Task<EventSessionDto> CreateAsync(int eventId, SessionRequest request, CancellationToken ct);

    Task<EventSessionDto> UpdateAsync(int id, SessionRequest request, CancellationToken ct);

    Task DeleteAsync(int id, CancellationToken ct);
}
