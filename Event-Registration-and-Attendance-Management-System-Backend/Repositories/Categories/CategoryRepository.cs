using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SEvent.Dtos.Categories;
using SEvent.Entities;
using SEvent.Models;

namespace SEvent.Repositories.Categories;

public sealed class CategoryRepository(AppDbContext db) : ICategoryRepository
{
    // BR-15: #7 là Public nên chỉ đếm sự kiện công khai, khớp với danh sách sự kiện khách xem được (FR-PA-02)
    private static readonly EventStatus[] PublicStatuses =
        [EventStatus.Published, EventStatus.RegistrationClosed, EventStatus.Completed];

    private IQueryable<Category> Active(Expression<Func<Category, bool>> filter) =>
        db.Categories.AsNoTracking()
            .Where(c => !c.IsDeleted)
            .Where(filter);

    // Select vào record (constructor theo vị trí) phải là bước cuối: EF Core không dịch được Where/OrderBy trên thuộc tính
    // của DTO dựng bằng constructor sang SQL (provider InMemory của test thì vẫn chạy).
    private IQueryable<CategoryDto> ToDtos(IQueryable<Category> categories) =>
        categories.Select(c => new CategoryDto(c.Id, c.Name, c.Description, db.Events.Count(e => e.CategoryId == c.Id && PublicStatuses.Contains(e.Status))));

    public async Task<IReadOnlyList<CategoryDto>> ListAsync(CancellationToken ct) =>
        await ToDtos(Active(_ => true).OrderBy(c => c.Name)).ToListAsync(ct);

    public Task<CategoryDto?> GetDtoAsync(int id, CancellationToken ct) =>
        ToDtos(Active(c => c.Id == id)).FirstOrDefaultAsync(ct);

    public Task<Category?> FindAsync(int id, CancellationToken ct) =>
        db.Categories.FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted, ct);

    // ToLower() được EF dịch thành LOWER() trong SQL, không chạy theo culture của .NET; StringComparison không dịch sang SQL được.
    // Không dựa vào collation của SQL Server để kết quả giống nhau trên DB InMemory của test.
    [SuppressMessage("Globalization", "CA1304", Justification = "EF dịch sang LOWER() trong SQL.")]
    [SuppressMessage("Globalization", "CA1311", Justification = "EF dịch sang LOWER() trong SQL.")]
    [SuppressMessage("Performance", "CA1862", Justification = "string.Equals(StringComparison) không dịch sang SQL.")]
    public Task<bool> NameExistsAsync(string name, int? exceptId, CancellationToken ct)
    {
        var lower = name.ToLower();
        return db.Categories.AnyAsync(c => !c.IsDeleted && c.Id != exceptId && c.Name.ToLower() == lower, ct);
    }

    public Task<bool> IsInUseAsync(int id, CancellationToken ct) =>
        db.Events.AnyAsync(e => e.CategoryId == id
            && e.Status != EventStatus.Completed && e.Status != EventStatus.Cancelled, ct);

    public async Task AddAsync(Category category, CancellationToken ct)
    {
        db.Categories.Add(category);
        await db.SaveChangesAsync(ct);
    }

    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}
