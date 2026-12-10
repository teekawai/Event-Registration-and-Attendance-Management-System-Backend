namespace SEvent.Dtos.Events;

/// <summary>Đơn vị tổ chức và người liên hệ (FR-PA-03).</summary>
public sealed record EventOrganiserDto(int Id, string FullName, string? Organization, string Email, string? Phone);
