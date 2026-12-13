using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SEvent.Common.Paging;
using SEvent.Dtos.Users;
using SEvent.Entities;
using SEvent.Models;

namespace SEvent.Repositories.Users;

public sealed class UserRepository(AppDbContext db) : IUserRepository
{
    // FR-AD-01: các cột sắp xếp được
    private static readonly Dictionary<string, Expression<Func<User, object?>>> Sorts = new()
    {
        ["fullName"] = u => u.FullName,
        ["email"] = u => u.Email,
        ["createdAt"] = u => u.CreatedAt,
    };

    public Task<User?> FindByEmailAsync(string normalizedEmail, CancellationToken ct) =>
        db.Users.AsNoTracking().Include(u => u.Roles).FirstOrDefaultAsync(u => u.Email == normalizedEmail, ct);

    public Task<User?> FindByIdAsync(int id, CancellationToken ct) =>
        db.Users.AsNoTracking().Include(u => u.Roles).FirstOrDefaultAsync(u => u.Id == id, ct);

    public Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken ct) =>
        db.Users.AnyAsync(u => u.Email == normalizedEmail, ct);

    public async Task AddAsync(User user, CancellationToken ct)
    {
        db.Users.Add(user);
        await db.SaveChangesAsync(ct);
    }

    public async Task<PagedResult<UserListItemDto>> ListAsync(UserQuery query, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(query);

        var users = db.Users.AsNoTracking();
        if (query.Keyword is { } keyword)
        {
            users = users.Where(u => u.FullName.Contains(keyword) || u.Email.Contains(keyword));
        }

        // FR-AD-01: lọc tài khoản có role này, tài khoản nhiều role xuất hiện ở mọi bộ lọc tương ứng (A1)
        if (query.Role is { } role)
        {
            users = users.Where(u => u.Roles.Any(r => r.Role == role));
        }

        // FR-AD-01 bước 2: mặc định mới tạo trước
        var page = await users
            .ApplySort(query.Sort, Sorts, "-createdAt")
            .ThenBy(u => u.Id)
            .Select(u => new UserListItemDto(
                u.Id,
                u.Email,
                u.FullName,
                u.Roles.Select(r => r.Role).ToList(),
                u.Phone,
                u.Organization,
                u.PasswordHash != null,
                u.CreatedAt))
            .ToPagedResultAsync(query, ct);

        // A1: sắp role trong bộ nhớ theo cùng thứ tự với token và /auth/me (RoleOrdering)
        return page with { Items = [.. page.Items.Select(u => u with { Roles = u.Roles.InDisplayOrder() })] };
    }

    public Task<List<OrganiserOptionDto>> ListOrganiserOptionsAsync(CancellationToken ct) =>
        db.Users.AsNoTracking()
            .Where(u => u.Roles.Any(r => r.Role == Role.Organiser))
            .OrderBy(u => u.FullName)
            .ThenBy(u => u.Id)
            .Select(u => new OrganiserOptionDto(u.Id, u.FullName, u.Organization))
            .ToListAsync(ct);

    public Task<User?> FindForUpdateAsync(string normalizedEmail, CancellationToken ct) =>
        db.Users.Include(u => u.Roles).FirstOrDefaultAsync(u => u.Email == normalizedEmail, ct);

    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}
