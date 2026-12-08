using System.ComponentModel.DataAnnotations;
using SEvent.Common.Paging;

namespace SEvent.Dtos.Feedbacks;

/// <summary>#44 Gửi đánh giá (FR-PA-07, BR-32).</summary>
public class CreateFeedbackRequest
{
    [Required(ErrorMessage = "Số sao là bắt buộc.")]
    [Range(1, 5, ErrorMessage = "Số sao từ 1 đến 5.")]
    public int? Rating { get; set; }

    [StringLength(1000, ErrorMessage = "Nhận xét tối đa 1000 ký tự.")]
    public string? Comment { get; set; }
}

/// <summary>#45 Tham số lọc (FR-OR-15). Sắp xếp được theo <c>createdAt</c> (mặc định <c>-createdAt</c>), <c>rating</c>.</summary>
public class FeedbackQuery : PagedRequest
{
    [Range(1, 5, ErrorMessage = "Số sao lọc từ 1 đến 5.")]
    public int? Rating { get; set; }
}

/// <summary>Response của #44.</summary>
public sealed record FeedbackDto(int Id, int RegistrationId, int SessionId, int Rating, string? Comment, DateTimeOffset CreatedAt);

/// <summary>1 dòng của #45. <see cref="ParticipantName"/> là <c>null</c> khi Speaker xem (ẩn danh, FR-SP-03).</summary>
public sealed record FeedbackItemDto(int Id, int Rating, string? Comment, string? ParticipantName, DateTimeOffset CreatedAt);

/// <summary>
/// #45 Danh sách đánh giá có phân trang (api-contract.md mục 1.5) kèm thống kê của cả phiên (không theo bộ lọc):
/// <see cref="AverageRating"/> làm tròn 2 chữ số, <c>null</c> khi chưa có đánh giá (BR-32).
/// </summary>
public sealed record SessionFeedbacksDto(
    int SessionId,
    decimal? AverageRating,
    int FeedbackCount,
    IReadOnlyList<FeedbackItemDto> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);
