using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SEvent.Common.Paging;
using SEvent.Dtos.Venues;
using SEvent.Entities;
using SEvent.Models;

namespace SEvent.Repositories.Venues;

public sealed class VenueRepository(AppDbContext db) : IVenueRepository
{
    /// <summary>Trường được sắp xếp ở #11 (api-contract.md mục 1.5).</summary>
    private static readonly Dictionary<string, Expression<Func<Venue, object?>>> SortFields = new()
    {
        ["name"] = v => v.Name,
        ["capacity"] = v => v.Capacity,
        ["createdAt"] = v => v.CreatedAt,
    };

    private static readonly Expression<Func<Venue, VenueDto>> ToDto = v => new VenueDto(v.Id, v.Name, v.Address, v.Capacity);

    private IQueryable<Venue> Active => db.Venues.AsNoTracking().Where(v => !v.IsDeleted);

    public Task<PagedResult<VenueDto>> ListAsync(VenueQuery query, CancellationToken ct)
    {
        var venues = Active;
        if (query.Keyword is { } keyword)
        {
            // Collation mặc định của SQL Server không phân biệt hoa thường
            venues = venues.Where(v => v.Name.Contains(keyword) || v.Address.Contains(keyword));
        }

        if (query.MinCapacity is { } minCapacity)
        {
            venues = venues.Where(v => v.Capacity >= minCapacity);
        }

        return venues
            .ApplySort(query.Sort, SortFields, "name")
            .ThenBy(v => v.Id)
            .Select(ToDto)
            .ToPagedResultAsync(query, ct);
    }

    public Task<VenueDto?> GetDtoAsync(int id, CancellationToken ct) =>
        Active.Where(v => v.Id == id).Select(ToDto).FirstOrDefaultAsync(ct);

    public Task<Venue?> FindAsync(int id, CancellationToken ct) =>
        db.Venues.FirstOrDefaultAsync(v => v.Id == id && !v.IsDeleted, ct);

    // ToLower() được EF dịch thành LOWER() trong SQL, không chạy theo culture của .NET; StringComparison không dịch sang SQL được.
    // Không dựa vào collation của SQL Server để kết quả giống nhau trên DB InMemory của test.
    [SuppressMessage("Globalization", "CA1304", Justification = "EF dịch sang LOWER() trong SQL.")]
    [SuppressMessage("Globalization", "CA1311", Justification = "EF dịch sang LOWER() trong SQL.")]
    [SuppressMessage("Performance", "CA1862", Justification = "string.Equals(StringComparison) không dịch sang SQL.")]
    public Task<bool> NameExistsAsync(string name, int? exceptId, CancellationToken ct)
    {
        var lower = name.ToLower();
        return db.Venues.AnyAsync(v => !v.IsDeleted && v.Id != exceptId && v.Name.ToLower() == lower, ct);
    }

    public Task<int?> MaxUnfinishedSessionCapacityAsync(int id, DateTimeOffset now, CancellationToken ct) =>
        db.Sessions
            .Where(s => s.VenueId == id && s.EndAt > now && s.Event.Status != EventStatus.Cancelled)
            .MaxAsync(s => (int?)s.Capacity, ct);

    public Task<bool> IsInUseAsync(int id, CancellationToken ct) =>
        db.Sessions.AnyAsync(s => s.VenueId == id
            && s.Event.Status != EventStatus.Completed && s.Event.Status != EventStatus.Cancelled, ct);

    public async Task AddAsync(Venue venue, CancellationToken ct)
    {
        db.Venues.Add(venue);
        await db.SaveChangesAsync(ct);
    }

    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}
