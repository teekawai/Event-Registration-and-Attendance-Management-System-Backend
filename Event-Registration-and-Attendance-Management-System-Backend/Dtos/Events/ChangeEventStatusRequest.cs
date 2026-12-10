using System.ComponentModel.DataAnnotations;
using SEvent.Entities;

namespace SEvent.Dtos.Events;

/// <summary>FR-OR-02. <see cref="Note"/> bắt buộc khi chuyển sang <c>Cancelled</c>.</summary>
public class ChangeEventStatusRequest
{
    [Required(ErrorMessage = "Trạng thái mới là bắt buộc.")]
    public EventStatus? ToStatus { get; set; }

    [StringLength(500, ErrorMessage = "Ghi chú tối đa 500 ký tự.")]
    public string? Note { get; set; }
}
