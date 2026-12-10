using System.ComponentModel.DataAnnotations;

namespace SEvent.Dtos.Categories;

/// <summary>Body của #8 thêm và #9 sửa loại sự kiện (FR-AD-04).</summary>
public sealed class CategoryRequest
{
    // BR-40
    [Required(ErrorMessage = "Tên loại sự kiện là bắt buộc.")]
    [StringLength(100, ErrorMessage = "Tên loại sự kiện tối đa 100 ký tự.")]
    public string? Name { get; set; }

    [StringLength(500, ErrorMessage = "Mô tả tối đa 500 ký tự.")]
    public string? Description { get; set; }
}
