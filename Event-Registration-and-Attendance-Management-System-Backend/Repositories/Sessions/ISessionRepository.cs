using Microsoft.EntityFrameworkCore.Storage;
using SEvent.Entities;

namespace SEvent.Repositories.Sessions;

/// <summary>Truy vấn phiên cho FR-OR-03 (#24–#26).</summary>
public interface ISessionRepository
{
    /// <summary>Phiên kèm sự kiện, có theo dõi thay đổi, để xóa.</summary>
    Task<Session?> FindAsync(int id, CancellationToken ct);

    /// <summary>Như <see cref="FindAsync"/> nhưng khóa hàng phiên tới hết transaction, cùng khóa với đăng ký (BR-22).</summary>
    Task<Session?> LockAsync(int id, CancellationToken ct);

    /// <summary>
    /// Sức chứa của địa điểm chưa xóa, <c>null</c> nếu không có. Khóa hàng địa điểm tới hết transaction
    /// để kiểm tra trùng giờ (BR-19) của các thao tác ghi phiên cùng địa điểm chạy lần lượt.
    /// </summary>
    Task<int?> LockVenueCapacityAsync(int venueId, CancellationToken ct);

    /// <summary>BR-19: có phiên khác cùng địa điểm, thuộc sự kiện chưa <c>Cancelled</c>, trùng khoảng <c>[startAt, endAt)</c>.</summary>
    Task<bool> HasVenueConflictAsync(
        int venueId, DateTimeOffset startAt, DateTimeOffset endAt, int? exceptSessionId, CancellationToken ct);

    /// <summary>Số chỗ đã dùng: <c>Confirmed</c> + <c>Attended</c> (BR-20).</summary>
    Task<int> CountOccupiedAsync(int sessionId, CancellationToken ct);

    /// <summary>BR-21: có lượt đăng ký nào, kể cả đã hủy.</summary>
    Task<bool> HasRegistrationsAsync(int sessionId, CancellationToken ct);

    void Add(Session session);

    void Remove(Session session);

    Task SaveChangesAsync(CancellationToken ct);

    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken ct);
}
