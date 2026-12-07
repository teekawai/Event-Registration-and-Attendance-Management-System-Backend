namespace SEvent.Entities;

/// <summary>BR-31: tối đa 1 đánh giá cho 1 lượt Attended, không sửa, không xóa.</summary>
public class Feedback
{
    public int Id { get; set; }

    public int RegistrationId { get; set; }

    /// <summary>1–5 sao.</summary>
    public short Rating { get; set; }

    public string? Comment { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public Registration Registration { get; set; } = null!;
}
