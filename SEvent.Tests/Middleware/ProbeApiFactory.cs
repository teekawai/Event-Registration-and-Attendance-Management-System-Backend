using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using SEvent.Common.Auth;
using SEvent.Common.Errors;
using SEvent.Common.Paging;
using SEvent.Tests.Infrastructure;

namespace SEvent.Tests.Middleware;

/// <summary>API test có thêm <see cref="ProbeController"/> để kiểm tra format lỗi chung mà không phụ thuộc endpoint thật.</summary>
public sealed class ProbeApiFactory : SEventApiFactory
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureServices(s => s.AddControllers().AddApplicationPart(typeof(ProbeController).Assembly));
    }
}

[ApiController]
[Route("api/test-probe")]
[System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1822", Justification = "MVC chỉ nhận action là instance method.")]
public sealed class ProbeController : ControllerBase
{
    [HttpGet("app-exception")]
    public IActionResult ThrowAppException() =>
        throw new AppException(ErrorCodes.ScheduleConflict, "Phiên bị trùng giờ.",
            new Dictionary<string, string[]> { ["startAt"] = ["Trùng giờ với phiên khác."] });

    [HttpGet("app-exception-extra")]
    public IActionResult ThrowAppExceptionWithExtra() =>
        throw new AppException(ErrorCodes.XmlInvalid, "File XML không hợp lệ.")
        {
            Extra = new Dictionary<string, object?> { ["stage"] = "Schema" },
        };

    [HttpGet("unhandled")]
    public IActionResult ThrowUnhandled() => throw new InvalidOperationException("secret-table-name users");

    [HttpPost("echo")]
    public ActionResult<ProbeBody> Echo(ProbeBody body) => body;

    [HttpGet("paged")]
    public ActionResult<PagedRequest> Paged([FromQuery] PagedRequest request) => request;

    [Authorize]
    [HttpGet("authorized")]
    public ActionResult<int> Authorized([FromServices] ICurrentUser user) => user.Id;

    [Authorize(Roles = AppRoles.Admin)]
    [HttpGet("admin")]
    public IActionResult AdminOnly() => Ok();
}

public sealed class ProbeBody
{
    [Required(ErrorMessage = "Họ tên là bắt buộc.")]
    public string? FullName { get; set; }

    [Range(1, 100, ErrorMessage = "Sức chứa từ 1 đến 100.")]
    public int Capacity { get; set; } = 1;

    public DateTimeOffset? StartAt { get; set; }
}
