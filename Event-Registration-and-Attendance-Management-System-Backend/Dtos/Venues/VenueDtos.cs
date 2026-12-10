using System.ComponentModel.DataAnnotations;
using SEvent.Common.Paging;

namespace SEvent.Dtos.Venues;

/// <summary>Một địa điểm trong #11, #12, cũng là response của #13, #14.</summary>
public sealed record VenueDto(int Id, string Name, string Address, int Capacity);

/// <summary>Body của #13 thêm và #14 sửa địa điểm (FR-AD-05).</summary>
public sealed class VenueRequest
{
    // BR-40
    [Required(ErrorMessage = "Tên địa điểm là bắt buộc.")]
    [StringLength(150, ErrorMessage = "Tên địa điểm tối đa 150 ký tự.")]
    public string? Name { get; set; }

    // BR-40
    [Required(ErrorMessage = "Địa chỉ là bắt buộc.")]
    [StringLength(300, ErrorMessage = "Địa chỉ tối đa 300 ký tự.")]
    public string? Address { get; set; }

    // BR-40
    [Required(ErrorMessage = "Sức chứa là bắt buộc.")]
    [Range(1, int.MaxValue, ErrorMessage = "Sức chứa phải ≥ 1.")]
    public int? Capacity { get; set; }
}

/// <summary>Query của #11: <c>q</c> tìm trên tên và địa chỉ, <c>minCapacity</c> lọc sức chứa tối thiểu.</summary>
public sealed class VenueQuery : PagedRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Sức chứa tối thiểu phải ≥ 1.")]
    public int? MinCapacity { get; set; }
}
