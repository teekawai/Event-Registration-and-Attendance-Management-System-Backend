namespace SEvent.Entities;

/// <summary>Trạng thái lượt đăng ký; danh sách chờ và điểm danh nằm ở đây. Lưu DB dạng chuỗi.</summary>
public enum RegistrationStatus
{
    Confirmed,
    Waitlisted,
    Cancelled,
    Attended,
    Absent,
}
