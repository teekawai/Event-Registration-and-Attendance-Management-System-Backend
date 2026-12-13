using SEvent.Dtos.Categories;
using SEvent.Entities;

namespace SEvent.Repositories.Categories;

public interface ICategoryRepository
{
    /// <summary>Loại chưa xóa, sắp theo tên, kèm số sự kiện.</summary>
    Task<IReadOnlyList<CategoryDto>> ListAsync(CancellationToken ct);

    Task<CategoryDto?> GetDtoAsync(int id, CancellationToken ct);

    /// <summary>Loại chưa xóa (có theo dõi để sửa).</summary>
    Task<Category?> FindAsync(int id, CancellationToken ct);

    /// <summary>BR-40: đã có loại chưa xóa trùng tên (không phân biệt hoa thường), bỏ qua <paramref name="exceptId"/>.</summary>
    Task<bool> NameExistsAsync(string name, int? exceptId, CancellationToken ct);

    /// <summary>BR-41: có sự kiện chưa <c>Completed</c>/<c>Cancelled</c> thuộc loại này.</summary>
    Task<bool> IsInUseAsync(int id, CancellationToken ct);

    Task AddAsync(Category category, CancellationToken ct);

    Task SaveChangesAsync(CancellationToken ct);
}
