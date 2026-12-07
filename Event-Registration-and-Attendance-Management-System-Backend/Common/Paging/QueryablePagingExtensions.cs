using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SEvent.Common.Errors;

namespace SEvent.Common.Paging;

/// <summary>Sắp xếp và phân trang cho truy vấn EF Core (api-contract.md mục 1.5).</summary>
public static class QueryablePagingExtensions
{
    /// <summary>
    /// Sắp xếp theo chuỗi <c>sort</c> (ví dụ <c>-startAt,name</c>). Chỉ cho các trường trong <paramref name="allowed"/>
    /// (key camelCase); trường khác → <c>400 VALIDATION_FAILED</c>. <paramref name="sort"/> rỗng thì dùng <paramref name="defaultSort"/>.
    /// </summary>
    public static IOrderedQueryable<T> ApplySort<T>(
        this IQueryable<T> query,
        string? sort,
        IReadOnlyDictionary<string, Expression<Func<T, object?>>> allowed,
        string defaultSort)
    {
        ArgumentNullException.ThrowIfNull(allowed);

        var parts = (string.IsNullOrWhiteSpace(sort) ? defaultSort : sort)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        IOrderedQueryable<T>? ordered = null;
        foreach (var part in parts)
        {
            var descending = part.StartsWith('-');
            var field = descending ? part[1..] : part;
            if (!allowed.TryGetValue(field, out var key))
            {
                var message = $"Không sắp xếp được theo '{field}'. Trường hợp lệ: {string.Join(", ", allowed.Keys)}.";
                throw new AppException(ErrorCodes.ValidationFailed, message, new Dictionary<string, string[]> { ["sort"] = [message] });
            }

            ordered = (ordered, descending) switch
            {
                (null, false) => query.OrderBy(key),
                (null, true) => query.OrderByDescending(key),
                (_, false) => ordered.ThenBy(key),
                (_, true) => ordered.ThenByDescending(key),
            };
        }

        return ordered ?? throw new ArgumentException("Default sort must not be empty.", nameof(defaultSort));
    }

    /// <summary>Đếm tổng rồi lấy đúng trang. Gọi sau khi đã lọc và sắp xếp, trước đó <c>Select</c> ra DTO.</summary>
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(this IQueryable<T> query, PagedRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);

        var total = await query.CountAsync(ct);

        // Tính bằng long để page lớn không tràn int; trang vượt quá thì rỗng, không lỗi (api-contract.md mục 1.5)
        var offset = (long)(request.Page - 1) * request.PageSize;
        if (offset >= total)
        {
            return new PagedResult<T>([], request.Page, request.PageSize, total);
        }

        var items = await query
            .Skip((int)offset)
            .Take(request.PageSize)
            .ToListAsync(ct);

        return new PagedResult<T>(items, request.Page, request.PageSize, total);
    }
}
