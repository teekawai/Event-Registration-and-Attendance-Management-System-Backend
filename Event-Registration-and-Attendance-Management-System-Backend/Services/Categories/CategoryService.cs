using SEvent.Common.Errors;
using SEvent.Dtos.Categories;
using SEvent.Entities;
using SEvent.Repositories.Categories;

namespace SEvent.Services.Categories;

public sealed class CategoryService(ICategoryRepository categories, TimeProvider time) : ICategoryService
{
    public Task<IReadOnlyList<CategoryDto>> ListAsync(CancellationToken ct) => categories.ListAsync(ct);

    public async Task<CategoryDto> CreateAsync(CategoryRequest request, CancellationToken ct)
    {
        var name = request.Name!.Trim();
        await EnsureNameFreeAsync(name, null, ct);

        var now = time.GetUtcNow();
        var category = new Category
        {
            Name = name,
            Description = Normalize(request.Description),
            CreatedAt = now,
            UpdatedAt = now,
        };
        await categories.AddAsync(category, ct);
        return new CategoryDto(category.Id, category.Name, category.Description, 0);
    }

    public async Task<CategoryDto> UpdateAsync(int id, CategoryRequest request, CancellationToken ct)
    {
        var category = await categories.FindAsync(id, ct) ?? throw NotFound();
        var name = request.Name!.Trim();
        await EnsureNameFreeAsync(name, id, ct);

        category.Name = name;
        category.Description = Normalize(request.Description);
        category.UpdatedAt = time.GetUtcNow();
        await categories.SaveChangesAsync(ct);
        return (await categories.GetDtoAsync(id, ct))!;
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var category = await categories.FindAsync(id, ct) ?? throw NotFound();

        // BR-41: không xóa loại đang dùng bởi sự kiện chưa Completed/Cancelled
        if (await categories.IsInUseAsync(id, ct))
        {
            throw AppException.Conflict("Loại đang được sử dụng.");
        }

        // BR-41: xóa mềm, sự kiện cũ vẫn hiển thị đúng tên loại
        category.IsDeleted = true;
        category.UpdatedAt = time.GetUtcNow();
        await categories.SaveChangesAsync(ct);
    }

    // BR-40: tên duy nhất trong bản ghi chưa xóa, không phân biệt hoa thường
    private async Task EnsureNameFreeAsync(string name, int? exceptId, CancellationToken ct)
    {
        if (await categories.NameExistsAsync(name, exceptId, ct))
        {
            throw AppException.Conflict("Tên loại sự kiện đã tồn tại.", "name");
        }
    }

    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static AppException NotFound() => AppException.NotFound("Không tìm thấy loại sự kiện.");
}
