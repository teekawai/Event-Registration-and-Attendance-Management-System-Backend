using System.ComponentModel.DataAnnotations;

namespace SEvent.Dtos.Sessions;

/// <summary>FR-OR-03, dùng cho cả thêm (#24) và sửa (#25). BR-18, BR-19 kiểm tra trong service.</summary>
public class SessionRequest
{
    [Required(ErrorMessage = "Tiêu đề phiên là bắt buộc.")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Tiêu đề phiên tối đa 200 ký tự.")]
    public string Title { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Địa điểm là bắt buộc.")]
    public int VenueId { get; set; }

    [Required(ErrorMessage = "Thời gian bắt đầu là bắt buộc.")]
    public DateTimeOffset? StartAt { get; set; }

    [Required(ErrorMessage = "Thời gian kết thúc là bắt buộc.")]
    public DateTimeOffset? EndAt { get; set; }

    // BR-19: capacity ≥ 1; giới hạn trên theo địa điểm kiểm tra trong service
    [Range(1, int.MaxValue, ErrorMessage = "Sức chứa phải từ 1 trở lên.")]
    public int Capacity { get; set; }
}
