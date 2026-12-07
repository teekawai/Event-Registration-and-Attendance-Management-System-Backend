namespace SEvent.Entities;

/// <summary>Speaker được gán vào phiên. Khóa chính (SessionId, UserId).</summary>
public class SessionSpeaker
{
    public int SessionId { get; set; }

    public int UserId { get; set; }

    public Session Session { get; set; } = null!;

    public User User { get; set; } = null!;
}
