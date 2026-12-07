namespace SEvent.Common.Paging;

/// <summary>Response danh sách có phân trang (api-contract.md mục 1.5).</summary>
public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount)
{
    public int TotalPages => TotalCount == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}
