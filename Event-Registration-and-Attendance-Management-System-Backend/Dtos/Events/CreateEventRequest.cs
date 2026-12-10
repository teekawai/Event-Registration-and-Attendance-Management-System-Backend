using System.ComponentModel.DataAnnotations;

namespace SEvent.Dtos.Events;

/// <summary>FR-AD-06. Quy tắc thời gian BR-10 kiểm tra trong service.</summary>
public class CreateEventRequest
{
    [Required(ErrorMessage = "Tên sự kiện là bắt buộc.")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Tên sự kiện tối đa 200 ký tự.")]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Loại sự kiện là bắt buộc.")]
    public int CategoryId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Organiser là bắt buộc.")]
    public int OrganiserId { get; set; }

    [Required(ErrorMessage = "Thời gian bắt đầu là bắt buộc.")]
    public DateTimeOffset? StartAt { get; set; }

    [Required(ErrorMessage = "Thời gian kết thúc là bắt buộc.")]
    public DateTimeOffset? EndAt { get; set; }

    [Required(ErrorMessage = "Hạn đăng ký là bắt buộc.")]
    public DateTimeOffset? RegistrationDeadline { get; set; }
}
