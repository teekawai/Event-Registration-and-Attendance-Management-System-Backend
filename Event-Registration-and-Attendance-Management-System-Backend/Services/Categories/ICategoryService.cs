using SEvent.Dtos.Categories;

namespace SEvent.Services.Categories;

/// <summary>FR-AD-04 Quản lý loại sự kiện (#7–#10).</summary>
public interface ICategoryService
{
    Task<IReadOnlyList<CategoryDto>> ListAsync(CancellationToken ct);

    Task<CategoryDto> CreateAsync(CategoryRequest request, CancellationToken ct);

    Task<CategoryDto> UpdateAsync(int id, CategoryRequest request, CancellationToken ct);

    Task DeleteAsync(int id, CancellationToken ct);
}
