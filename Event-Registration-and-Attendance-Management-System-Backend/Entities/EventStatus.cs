namespace SEvent.Entities;

/// <summary>Trạng thái sự kiện (sơ đồ ở doc/srs/01-business-rules.md). Lưu DB dạng chuỗi.</summary>
public enum EventStatus
{
    Draft,
    Published,
    RegistrationClosed,
    Completed,
    Cancelled,
}
