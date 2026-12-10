using SEvent.Entities;

namespace SEvent.Dtos.Xml;

/// <summary>#51 Kết quả nhập XML (FR-OR-14 bước 5).</summary>
public sealed record XmlImportResultDto(int Imported, int CreatedAccounts, IReadOnlyList<XmlActivationCodeDto> ActivationCodes);

/// <summary>Mã kích hoạt của tài khoản vừa tạo khi nhập, trả nguyên văn một lần (BR-08, BR-54).</summary>
public sealed record XmlActivationCodeDto(string Email, string ActivationCode);

/// <summary>Một lỗi của file XML (BR-52): dòng/cột trong file, thứ tự dòng <c>&lt;registration&gt;</c> (0 = cả file), tên trường.</summary>
public sealed record XmlErrorDto(int Line, int Column, int Row, string? Field, string Message);

/// <summary>File trả về cho #50, #52.</summary>
public sealed record XmlFileDto(byte[] Content, string ContentType, string FileName);

/// <summary>Sự kiện đang nhập/xuất.</summary>
public sealed record XmlEventInfo(int Id, int OrganiserId, EventStatus Status, string CategoryName);

/// <summary>Phiên của sự kiện, kèm số chỗ đã chiếm (<c>Confirmed</c> + <c>Attended</c>, BR-22 mục 5).</summary>
public sealed record XmlSessionInfo(int Id, DateTimeOffset StartAt, DateTimeOffset EndAt, int Capacity, int Taken);

/// <summary>Tài khoản đã có theo email.</summary>
public sealed record XmlUserInfo(int Id, string Email, IReadOnlyList<Role> Roles);

/// <summary>Lượt đăng ký còn hiệu lực (khác <c>Cancelled</c>) của tài khoản đã có, dùng cho BR-22 mục 3–4.</summary>
public sealed record XmlActiveRegistration(
    int ParticipantId, int SessionId, RegistrationStatus Status, DateTimeOffset StartAt, DateTimeOffset EndAt);

/// <summary>Một dòng của file xuất (BR-50, BR-51).</summary>
public sealed record XmlExportRow(
    string Email, string FullName, string? Phone, int SessionId, DateTimeOffset SessionStartAt, RegistrationStatus Status);
