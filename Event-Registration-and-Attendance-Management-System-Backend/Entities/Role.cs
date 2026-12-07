namespace SEvent.Entities;

/// <summary>Role của tài khoản (A1, bảng <c>user_roles</c>). Lưu DB dạng chuỗi.</summary>
public enum Role
{
    Admin,
    Organiser,
    Staff,
    Speaker,
    Participant,
}
