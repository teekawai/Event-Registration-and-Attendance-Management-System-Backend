namespace SEvent.Entities;

/// <summary>Role của tài khoản. Mỗi email đúng 1 role (A1). Lưu DB dạng chuỗi.</summary>
public enum Role
{
    Admin,
    Organiser,
    Staff,
    Speaker,
    Participant,
}
