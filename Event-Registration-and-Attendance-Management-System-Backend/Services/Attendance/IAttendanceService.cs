using SEvent.Dtos.Attendance;

namespace SEvent.Services.Attendance;

public interface IAttendanceService
{
    Task<CheckInResultDto> CheckInAsync(int sessionId, CheckInRequest request, CancellationToken ct);

    Task<FinalizeResultDto> FinalizeAsync(int sessionId, CancellationToken ct);

    Task<AttendanceSummaryDto> GetSummaryAsync(int sessionId, CancellationToken ct);

    Task<IReadOnlyList<StaffSessionDto>> ListMyStaffSessionsAsync(CancellationToken ct);
}
