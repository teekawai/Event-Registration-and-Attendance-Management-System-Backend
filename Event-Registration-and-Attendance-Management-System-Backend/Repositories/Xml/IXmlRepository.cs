using SEvent.Dtos.Xml;
using SEvent.Entities;

namespace SEvent.Repositories.Xml;

/// <summary>Truy vấn cho nhập/xuất XML (FR-OR-13, FR-OR-14).</summary>
public interface IXmlRepository
{
    Task<XmlEventInfo?> FindEventAsync(int eventId, CancellationToken ct);

    /// <summary>BR-51: mọi lượt của sự kiện, sắp theo phiên (giờ bắt đầu, id) rồi <c>registered_at</c>.</summary>
    Task<List<XmlExportRow>> ListExportRowsAsync(int eventId, CancellationToken ct);

    /// <summary>Phiên của sự kiện, không khóa (kiểm tra trước khi mở transaction).</summary>
    Task<List<XmlSessionInfo>> ListSessionsAsync(int eventId, CancellationToken ct);

    /// <summary>Phiên của sự kiện; trên SQL Server khóa hàng (UPDLOCK) để 2 lần nhập/đăng ký không cùng lấy chỗ cuối (BR-22).</summary>
    Task<List<XmlSessionInfo>> LockSessionsAsync(int eventId, CancellationToken ct);

    Task<List<XmlUserInfo>> FindUsersAsync(IReadOnlyCollection<string> emails, CancellationToken ct);

    Task<List<XmlActiveRegistration>> ListActiveRegistrationsAsync(IReadOnlyCollection<int> participantIds, CancellationToken ct);

    /// <summary>Các mã trong <paramref name="codes"/> đã có trong DB (BR-26), 1 query.</summary>
    Task<List<string>> FindExistingCodesAsync(IReadOnlyCollection<string> codes, CancellationToken ct);

    void AddUser(User user);

    void AddRegistration(Registration registration);

    Task SaveChangesAsync(CancellationToken ct);

    /// <summary>BR-52: chạy trong 1 transaction (bỏ qua khi DB không hỗ trợ transaction, ví dụ InMemory của test).</summary>
    Task<T> InTransactionAsync<T>(Func<Task<T>> work, CancellationToken ct);
}
