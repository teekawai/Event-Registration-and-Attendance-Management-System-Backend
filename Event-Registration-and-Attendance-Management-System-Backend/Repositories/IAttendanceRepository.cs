using SEvent.Dtos.Attendance;
using SEvent.Entities;

namespace SEvent.Repositories;

/// <summary>Truy vấn điểm danh (FR-ST-01…05).</summary>
public interface IAttendanceRepository
{
    Task<AttendanceSessionInfo?> FindSessionAsync(int sessionId, CancellationToken ct);

    Task<bool> IsStaffOfEventAsync(int eventId, int userId, CancellationToken ct);

    Task<bool> IsSpeakerOfSessionAsync(int sessionId, int userId, CancellationToken ct);

    /// <summary>
    /// Lượt đăng ký trong phiên khớp mã (chữ hoa) hoặc email (chữ thường), kèm người tham gia, được theo dõi để cập nhật.
    /// Nhiều lượt cùng email (hủy rồi đăng ký lại) thì ưu tiên lượt chưa hủy mới nhất.
    /// </summary>
    Task<Registration?> FindForCheckInAsync(int sessionId, string code, string email, CancellationToken ct);

    /// <summary>Các lượt <c>Confirmed</c> của phiên, được theo dõi để cập nhật.</summary>
    Task<List<Registration>> ListConfirmedForUpdateAsync(int sessionId, CancellationToken ct);

    Task<SessionCounts> CountAsync(int sessionId, CancellationToken ct);

    Task<List<StaffSessionDto>> ListStaffSessionsAsync(int userId, CancellationToken ct);

    /// <summary>Lưu mọi thay đổi trong 1 lần <c>SaveChanges</c> (1 transaction).</summary>
    Task SaveChangesAsync(CancellationToken ct);
}
