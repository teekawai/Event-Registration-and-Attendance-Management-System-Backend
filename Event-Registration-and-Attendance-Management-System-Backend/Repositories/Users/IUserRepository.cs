using SEvent.Common.Paging;
using SEvent.Dtos.Users;
using SEvent.Entities;

namespace SEvent.Repositories.Users;

public interface IUserRepository
{
    /// <summary>Tìm theo email đã chuẩn hóa chữ thường (BR-01), kèm role.</summary>
    Task<User?> FindByEmailAsync(string normalizedEmail, CancellationToken ct);

    /// <summary>Tìm theo id, kèm role.</summary>
    Task<User?> FindByIdAsync(int id, CancellationToken ct);

    Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken ct);

    Task AddAsync(User user, CancellationToken ct);

    /// <summary>#4 FR-AD-01: tìm theo họ tên/email, lọc role, sắp xếp, phân trang (NFR-07).</summary>
    Task<PagedResult<UserListItemDto>> ListAsync(UserQuery query, CancellationToken ct);

    /// <summary>#6: mọi Organiser, sắp theo họ tên.</summary>
    Task<List<OrganiserOptionDto>> ListOrganiserOptionsAsync(CancellationToken ct);

    /// <summary>Tìm theo email đã chuẩn hóa, kèm role, được theo dõi để cập nhật (kích hoạt A4).</summary>
    Task<User?> FindForUpdateAsync(string normalizedEmail, CancellationToken ct);

    Task SaveChangesAsync(CancellationToken ct);
}
