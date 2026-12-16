using SEvent.Dtos.Staffing;
using SEvent.Entities;

namespace SEvent.Repositories.Staffing;

/// <summary>Truy vấn cho gán Staff vào sự kiện và Speaker vào phiên (FR-OR-04, FR-OR-05, FR-SP-01).</summary>
public interface IStaffingRepository
{
    /// <summary><c>organiser_id</c> của sự kiện; <c>null</c> nếu sự kiện không tồn tại.</summary>
    Task<int?> FindEventOrganiserIdAsync(int eventId, CancellationToken ct);

    /// <summary><c>organiser_id</c> của sự kiện chứa phiên; <c>null</c> nếu phiên không tồn tại.</summary>
    Task<int?> FindSessionOrganiserIdAsync(int sessionId, CancellationToken ct);

    /// <summary>Tài khoản theo email đã chuẩn hóa, kèm role, được theo dõi để cập nhật.</summary>
    Task<User?> FindUserForUpdateAsync(string normalizedEmail, CancellationToken ct);

    /// <summary>
    /// Tài khoản có lượt đăng ký (mọi trạng thái) hoặc phân công Staff/Speaker ở sự kiện của Organiser khác
    /// <paramref name="organiserId"/> không (BR-08).
    /// </summary>
    Task<bool> HasLinksOutsideOrganiserAsync(int userId, int organiserId, CancellationToken ct);

    /// <summary>Tài khoản có ít nhất 1 lượt đăng ký (mọi trạng thái) hoặc phân công Staff/Speaker không (BR-08).</summary>
    Task<bool> HasAnyLinkAsync(int userId, CancellationToken ct);

    Task<bool> IsStaffAsync(int eventId, int userId, CancellationToken ct);

    Task<bool> IsSpeakerAsync(int sessionId, int userId, CancellationToken ct);

    Task<List<AssignedPersonDto>> ListStaffAsync(int eventId, CancellationToken ct);

    Task<List<AssignedPersonDto>> ListSpeakersAsync(int sessionId, CancellationToken ct);

    Task<List<SpeakerSessionDto>> ListSpeakerSessionsAsync(int userId, CancellationToken ct);

    void AddUser(User user);

    void AddStaff(EventStaff staff);

    void AddSpeaker(SessionSpeaker speaker);

    /// <summary>Xóa phân công; <c>false</c> nếu không có.</summary>
    Task<bool> RemoveStaffAsync(int eventId, int userId, CancellationToken ct);

    /// <summary>Xóa phân công; <c>false</c> nếu không có.</summary>
    Task<bool> RemoveSpeakerAsync(int sessionId, int userId, CancellationToken ct);

    /// <summary>Lưu mọi thay đổi trong 1 lần <c>SaveChanges</c> (1 transaction).</summary>
    Task SaveChangesAsync(CancellationToken ct);
}
