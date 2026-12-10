using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEvent.Common.Auth;
using SEvent.Dtos.Attendance;
using SEvent.Services.Attendance;

namespace SEvent.Controllers;

/// <summary>Điểm danh: endpoint #33, #41–#43 trong api-contract.md (FR-ST-01, FR-ST-03…05).</summary>
[ApiController]
[Route("api")]
[Produces("application/json")]
public sealed class AttendanceController(IAttendanceService attendance) : ControllerBase
{
    private const string SummaryRoles = AppRoles.Admin + "," + AppRoles.Organiser + "," + AppRoles.Staff + "," + AppRoles.Speaker;

    /// <summary>#33 Các phiên của sự kiện Staff đang đăng nhập được gán (FR-ST-01).</summary>
    [HttpGet("me/staff-sessions")]
    [Authorize(Roles = AppRoles.Staff)]
    [ProducesResponseType<IReadOnlyList<StaffSessionDto>>(StatusCodes.Status200OK)]
    public Task<IReadOnlyList<StaffSessionDto>> MyStaffSessions(CancellationToken ct) =>
        attendance.ListMyStaffSessionsAsync(ct);

    /// <summary>#41 Check-in bằng mã đăng ký hoặc email trong phiên (FR-ST-03, BR-28, BR-30).</summary>
    [HttpPost("sessions/{sessionId:int}/attendance/check-in")]
    [Authorize(Roles = AppRoles.Staff)]
    [ProducesResponseType<CheckInResultDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, "application/problem+json")]
    public Task<CheckInResultDto> CheckIn(int sessionId, CheckInRequest request, CancellationToken ct) =>
        attendance.CheckInAsync(sessionId, request, ct);

    /// <summary>#42 Chốt điểm danh: các lượt còn Confirmed thành Absent (FR-ST-04, BR-29).</summary>
    [HttpPost("sessions/{sessionId:int}/attendance/finalize")]
    [Authorize(Roles = AppRoles.Staff)]
    [ProducesResponseType<FinalizeResultDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, "application/problem+json")]
    public Task<FinalizeResultDto> Finalize(int sessionId, CancellationToken ct) => attendance.FinalizeAsync(sessionId, ct);

    /// <summary>#43 Số liệu điểm danh của phiên (FR-ST-05).</summary>
    [HttpGet("sessions/{sessionId:int}/attendance/summary")]
    [Authorize(Roles = SummaryRoles)]
    [ProducesResponseType<AttendanceSummaryDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public Task<AttendanceSummaryDto> Summary(int sessionId, CancellationToken ct) => attendance.GetSummaryAsync(sessionId, ct);
}
