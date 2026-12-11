using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEvent.Common.Auth;
using SEvent.Dtos.Certificates;
using SEvent.Services.Certificates;

namespace SEvent.Controllers;

/// <summary>Chứng nhận: endpoint #46–#49 trong api-contract.md.</summary>
[ApiController]
[Route("api")]
[Produces("application/json")]
public sealed class CertificatesController(ICertificateService certificates) : ControllerBase
{
    /// <summary>#46 Danh sách xét điều kiện chứng nhận (FR-OR-10).</summary>
    [HttpGet("events/{eventId:int}/certificates/eligibility")]
    [Authorize(Roles = AppRoles.AdminOrOrganiser)]
    [ProducesResponseType<EligibilityDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public Task<EligibilityDto> GetEligibility(int eventId, [FromQuery] EligibilityQuery query, CancellationToken ct) =>
        certificates.GetEligibilityAsync(eventId, query, ct);

    /// <summary>#47 Cấp chứng nhận cho mọi người đủ điều kiện (FR-OR-11).</summary>
    [HttpPost("events/{eventId:int}/certificates/issue")]
    [Authorize(Roles = AppRoles.AdminOrOrganiser)]
    [ProducesResponseType<IssueCertificatesResult>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, "application/problem+json")]
    public Task<IssueCertificatesResult> Issue(int eventId, CancellationToken ct) => certificates.IssueAsync(eventId, ct);

    /// <summary>#48 Chứng nhận của Participant đang đăng nhập, mới nhất trước (FR-PA-08).</summary>
    [HttpGet("me/certificates")]
    [Authorize(Roles = AppRoles.Participant)]
    [ProducesResponseType<IReadOnlyList<MyCertificateDto>>(StatusCodes.Status200OK)]
    public Task<IReadOnlyList<MyCertificateDto>> ListMine(CancellationToken ct) => certificates.ListMineAsync(ct);

    /// <summary>#49 Chi tiết chứng nhận để in (FR-PA-08, BR-36).</summary>
    [HttpGet("certificates/{id:int}")]
    [Authorize]
    [ProducesResponseType<CertificateDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public Task<CertificateDetailDto> Get(int id, CancellationToken ct) => certificates.GetAsync(id, ct);
}
