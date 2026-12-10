using SEvent.Entities;

namespace SEvent.Repositories;

public interface IUserRepository
{
    /// <summary>Tìm theo email đã chuẩn hóa chữ thường (BR-01), kèm role.</summary>
    Task<User?> FindByEmailAsync(string normalizedEmail, CancellationToken ct);

    /// <summary>Tìm theo id, kèm role.</summary>
    Task<User?> FindByIdAsync(int id, CancellationToken ct);

    Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken ct);

    Task AddAsync(User user, CancellationToken ct);

    /// <summary>Tìm theo email đã chuẩn hóa, kèm role, được theo dõi để cập nhật (kích hoạt A4).</summary>
    Task<User?> FindForUpdateAsync(string normalizedEmail, CancellationToken ct);

    Task SaveChangesAsync(CancellationToken ct);
}
