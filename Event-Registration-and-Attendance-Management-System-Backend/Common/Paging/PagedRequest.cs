using System.ComponentModel.DataAnnotations;

namespace SEvent.Common.Paging;

/// <summary>Tham số query cho danh sách (api-contract.md mục 1.5, NFR-07). Dùng với <c>[FromQuery]</c>.</summary>
public class PagedRequest
{
    public const int DefaultPageSize = 10;
    public const int MaxPageSize = 100;

    [Range(1, int.MaxValue, ErrorMessage = "Trang phải ≥ 1.")]
    public int Page { get; set; } = 1;

    [Range(1, MaxPageSize, ErrorMessage = "Số bản ghi mỗi trang phải từ 1 đến 100.")]
    public int PageSize { get; set; } = DefaultPageSize;

    /// <summary>Ví dụ <c>-startAt,name</c>. Trường được phép do từng endpoint khai báo.</summary>
    [StringLength(200, ErrorMessage = "Tham số sắp xếp quá dài.")]
    public string? Sort { get; set; }

    [StringLength(200, ErrorMessage = "Từ khóa tìm kiếm tối đa 200 ký tự.")]
    public string? Q { get; set; }

    /// <summary>Từ khóa đã bỏ khoảng trắng thừa; <c>null</c> khi rỗng.</summary>
    public string? Keyword => string.IsNullOrWhiteSpace(Q) ? null : Q.Trim();
}
