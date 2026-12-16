using SEvent.Common.Paging;
using SEvent.Dtos.Events;
using SEvent.Entities;

namespace SEvent.Repositories.Events;

public interface IEventRepository
{
    /// <summary>
    /// Danh sách đã lọc theo <paramref name="query"/>. <paramref name="statuses"/> giới hạn phạm vi theo role (BR-15),
    /// trừ sự kiện của <paramref name="ownerId"/> (lấy mọi trạng thái);
    /// <paramref name="organiserId"/> khác null thì chỉ lấy sự kiện của Organiser đó.
    /// </summary>
    Task<PagedResult<EventListItemDto>> ListAsync(
        EventQuery query, IReadOnlyCollection<EventStatus>? statuses, int? organiserId, int? ownerId, CancellationToken ct);

    Task<EventDetailDto?> GetDetailAsync(int id, CancellationToken ct);

    Task<IReadOnlyList<EventStatusHistoryDto>> GetStatusHistoryAsync(int eventId, CancellationToken ct);

    /// <summary>Sự kiện có theo dõi thay đổi, để sửa hoặc đổi trạng thái.</summary>
    Task<Event?> FindAsync(int id, CancellationToken ct);

    /// <summary>Sự kiện kèm phiên, gán Staff/Speaker và lịch sử, để xóa cả cụm (BR-13).</summary>
    Task<Event?> FindForDeleteAsync(int id, CancellationToken ct);

    Task<bool> CategoryExistsAsync(int categoryId, CancellationToken ct);

    Task<bool> IsOrganiserAsync(int userId, CancellationToken ct);

    Task<bool> HasSessionsAsync(int eventId, CancellationToken ct);

    /// <summary>Có phiên nào nằm ngoài khoảng <c>[startAt, endAt]</c> không (BR-11, BR-18).</summary>
    Task<bool> HasSessionOutsideAsync(int eventId, DateTimeOffset startAt, DateTimeOffset endAt, CancellationToken ct);

    /// <summary>Các lượt ở <paramref name="statuses"/> của mọi phiên trong sự kiện, có theo dõi thay đổi (BR-16, BR-29). Gọi trong <see cref="InTransactionAsync{T}"/>: SQL Server khóa các hàng đọc được (<c>UPDLOCK</c>).</summary>
    Task<List<Registration>> GetRegistrationsAsync(int eventId, RegistrationStatus[] statuses, CancellationToken ct);

    void Add(Event entity);

    void Remove(Event entity);

    void AddRegistrationHistory(RegistrationStatusHistory history);

    /// <summary>Một lần lưu = 1 transaction, nên đổi trạng thái và ghi lịch sử nằm chung (BR-14, BR-16).</summary>
    Task SaveChangesAsync(CancellationToken ct);

    /// <summary>Chạy <paramref name="work"/> trong 1 transaction, giữ khóa hàng tới khi commit (BR-27, BR-29).</summary>
    Task<T> InTransactionAsync<T>(Func<Task<T>> work, CancellationToken ct);
}
