using SEvent.Dtos.Attendance;
using SEvent.Entities;

namespace SEvent.Repositories.Attendance;

/// <summary>Truy vấn điểm danh (FR-ST-01…05).</summary>
public interface IAttendanceRepository
{
    Task<AttendanceSessionInfo?> FindSessionAsync(int sessionId, CancellationToken ct);

    Task<bool> IsStaffOfEventAsync(int eventId, int userId, CancellationToken ct);

    Task<bool> IsSpeakerOfSessionAsync(int sessionId, int userId, CancellationToken ct);

    /// <summary>
    /// Id lượt đăng ký trong phiên khớp mã (chữ hoa) hoặc email (chữ thường); nhiều lượt cùng email (hủy rồi đăng ký lại)
    /// thì ưu tiên lượt chưa hủy mới nhất.
    /// </summary>
    Task<int?> FindForCheckInAsync(int sessionId, string code, string email, CancellationToken ct);

    /// <summary>
    /// Đọc lại lượt đăng ký kèm người tham gia, được theo dõi để cập nhật; trên SQL Server khóa hàng (UPDLOCK) để 2 lần
    /// check-in cùng lúc chạy lần lượt (BR-27, BR-28).
    /// </summary>
    Task<Registration> LockRegistrationAsync(int registrationId, CancellationToken ct);

    /// <summary>Các lượt <c>Confirmed</c> của phiên, được theo dõi để cập nhật; trên SQL Server khóa hàng (UPDLOCK, BR-29).</summary>
    Task<List<Registration>> LockConfirmedAsync(int sessionId, CancellationToken ct);

    Task<SessionCounts> CountAsync(int sessionId, CancellationToken ct);

    Task<List<StaffSessionDto>> ListStaffSessionsAsync(int userId, CancellationToken ct);

    Task SaveChangesAsync(CancellationToken ct);

    /// <summary>Chạy trong 1 transaction để khóa hàng có hiệu lực tới lúc ghi (bỏ qua khi DB không hỗ trợ, ví dụ InMemory của test).</summary>
    Task<T> InTransactionAsync<T>(Func<Task<T>> work, CancellationToken ct);
}
