using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SEvent.Common.Paging;
using SEvent.Dtos.Users;
using SEvent.Entities;
using SEvent.Models;

namespace SEvent.Repositories;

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

    public Task<PagedResult<UserListItemDto>> ListAsync(UserQuery query, CancellationToken ct)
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
        return users
            .ApplySort(query.Sort, Sorts, "-createdAt")
            .ThenBy(u => u.Id)
            .Select(u => new UserListItemDto(
                u.Id,
                u.Email,
                u.FullName,
                // A1: thứ tự Admin, Organiser, Staff, Speaker, Participant; role lưu dạng chuỗi nên không sắp theo cột
                // (SQL Server sẽ sắp theo bảng chữ cái), dùng CASE để thứ tự giống nhau trên mọi DB
                u.Roles.Select(r => r.Role)
                    .OrderBy(r => r == Role.Admin ? 0 : r == Role.Organiser ? 1 : r == Role.Staff ? 2 : r == Role.Speaker ? 3 : 4)
                    .ToList(),
                u.Phone,
                u.Organization,
                u.PasswordHash != null,
                u.CreatedAt))
            .ToPagedResultAsync(query, ct);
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
