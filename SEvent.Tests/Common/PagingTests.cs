using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SEvent.Common.Errors;
using SEvent.Common.Paging;
using SEvent.Entities;
using SEvent.Models;

namespace SEvent.Tests.Common;

public class PagingTests
{
    private static readonly Dictionary<string, Expression<Func<Venue, object?>>> VenueSorts = new()
    {
        ["name"] = v => v.Name,
        ["capacity"] = v => v.Capacity,
    };

    private static async Task<AppDbContext> CreateDbAsync(int venues)
    {
        var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);
        for (var i = 1; i <= venues; i++)
        {
            db.Venues.Add(new Venue { Name = $"Phòng {i:00}", Address = "A", Capacity = 100 - i });
        }

        await db.SaveChangesAsync();
        return db;
    }

    [Fact]
    public async Task ToPagedResultAsync_SecondPage_ReturnsSliceAndTotals()
    {
        await using var db = await CreateDbAsync(23);

        var result = await db.Venues.ApplySort(null, VenueSorts, "name")
            .Select(v => v.Name)
            .ToPagedResultAsync(new PagedRequest { Page = 2, PageSize = 10 }, CancellationToken.None);

        Assert.Equal(23, result.TotalCount);
        Assert.Equal(3, result.TotalPages);
        Assert.Equal(10, result.Items.Count);
        Assert.Equal("Phòng 11", result.Items[0]);
    }

    [Fact]
    public async Task ToPagedResultAsync_PageBeyondLast_ReturnsEmptyItems()
    {
        await using var db = await CreateDbAsync(3);

        var result = await db.Venues.ApplySort(null, VenueSorts, "name")
            .ToPagedResultAsync(new PagedRequest { Page = 5 }, CancellationToken.None);

        Assert.Empty(result.Items);
        Assert.Equal(3, result.TotalCount);
        Assert.Equal(1, result.TotalPages);
    }

    [Fact]
    public async Task ToPagedResultAsync_HugePage_ReturnsEmptyWithoutOverflow()
    {
        await using var db = await CreateDbAsync(3);

        // (30000000 - 1) * 100 vượt int.MaxValue
        var result = await db.Venues.ApplySort(null, VenueSorts, "name")
            .ToPagedResultAsync(new PagedRequest { Page = 30_000_000, PageSize = 100 }, CancellationToken.None);

        Assert.Empty(result.Items);
        Assert.Equal(3, result.TotalCount);
        Assert.Equal(30_000_000, result.Page);
    }

    [Fact]
    public async Task ApplySort_DescendingField_OrdersDescending()
    {
        await using var db = await CreateDbAsync(5);

        var names = await db.Venues.ApplySort("-name", VenueSorts, "name").Select(v => v.Name).ToListAsync();

        Assert.Equal(["Phòng 05", "Phòng 04", "Phòng 03", "Phòng 02", "Phòng 01"], names);
    }

    [Fact]
    public async Task ApplySort_UnknownField_ThrowsValidationFailed()
    {
        await using var db = await CreateDbAsync(1);

        var ex = Assert.Throws<AppException>(() => db.Venues.ApplySort("address", VenueSorts, "name"));

        Assert.Equal(ErrorCodes.ValidationFailed, ex.Code);
        Assert.Equal(400, ex.Status);
        Assert.NotNull(ex.Errors?["sort"]);
    }

    [Fact]
    public void TotalPages_NoItems_IsZero()
    {
        Assert.Equal(0, new PagedResult<int>([], 1, 10, 0).TotalPages);
    }
}
