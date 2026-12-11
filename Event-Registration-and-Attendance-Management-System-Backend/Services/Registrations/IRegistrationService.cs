using SEvent.Common.Paging;
using SEvent.Dtos.Registrations;

namespace SEvent.Services.Registrations;

/// <summary>Đăng ký phiên, hủy, danh sách chờ (FR-PA-04..06, FR-OR-06..08).</summary>
public interface IRegistrationService
{
    Task<RegistrationResultDto> RegisterAsync(int sessionId, CancellationToken ct);

    Task<RegistrationResultDto> CancelAsync(int id, CancellationToken ct);

    Task<PagedResult<MyRegistrationItemDto>> ListMineAsync(MyRegistrationQuery query, CancellationToken ct);

    Task<PagedResult<SessionRegistrationItemDto>> ListBySessionAsync(int sessionId, SessionRegistrationQuery query, CancellationToken ct);

    Task<RegistrationDetailDto> GetAsync(int id, CancellationToken ct);

    Task<IReadOnlyList<WaitlistItemDto>> ListWaitlistAsync(int sessionId, CancellationToken ct);

    /// <summary>BR-20, BR-23: đẩy danh sách chờ sau khi tăng sức chứa. Gọi trong transaction đang giữ khóa phiên.</summary>
    Task PromoteWaitlistAsync(int sessionId, CancellationToken ct);
}
