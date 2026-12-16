using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SEvent.Common.Auth;
using SEvent.Common.Errors;
using SEvent.Dtos.Xml;
using SEvent.Services.Xml;

namespace SEvent.Controllers;

/// <summary>Nhập/xuất XML: endpoint #50–#52 trong api-contract.md (FR-OR-13, FR-OR-14).</summary>
[ApiController]
[Route("api")]
[Authorize(Roles = AppRoles.AdminOrOrganiser)]
public sealed class XmlController(IRegistrationXmlService xml) : ControllerBase
{
    /// <summary>#50 Xuất danh sách đăng ký của sự kiện ra file XML (FR-OR-13, BR-51).</summary>
    [HttpGet("events/{eventId:int}/registrations/export")]
    [Produces("application/xml", "application/problem+json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> Export(int eventId, CancellationToken ct)
    {
        var file = await xml.ExportAsync(eventId, ct);
        return File(file.Content, file.ContentType, file.FileName);
    }

    /// <summary>#51 Nhập danh sách đăng ký từ file XML; lỗi thì không ghi gì (FR-OR-14, BR-52…BR-56).</summary>
    [HttpPost("events/{eventId:int}/registrations/import")]
    [Consumes("multipart/form-data")]
    // BR-56, #184: request quá lớn bị chặn trước khi đọc form, vẫn trả 400 XML_INVALID như FR-OR-14 2a
    [RequestSizeLimit(RegistrationXmlService.MaxRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = RegistrationXmlService.MaxRequestBytes)]
    [RejectOversizedXmlUpload]
    [Produces("application/json")]
    [ProducesResponseType<XmlImportResultDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<XmlImportResultDto> Import(int eventId, IFormFile? file, CancellationToken ct)
    {
        if (file is null)
        {
            throw new AppException(ErrorCodes.ValidationFailed, "Dữ liệu không hợp lệ.",
                new Dictionary<string, string[]> { ["file"] = ["Chọn file XML để nhập."] });
        }

        await using var stream = file.OpenReadStream();
        return await xml.ImportAsync(eventId, stream, file.Length, ct);
    }

    /// <summary>#52 Tải file XSD mẫu (BR-50).</summary>
    [HttpGet("xml/registrations.xsd")]
    [Produces("application/xml")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Schema()
    {
        var file = xml.GetSchema();
        return File(file.Content, file.ContentType, file.FileName);
    }

    /// <summary>
    /// Chạy trước model binding: <c>Content-Length</c> đã vượt giới hạn thì trả lỗi XML ngay, không nhận file.
    /// Request không có <c>Content-Length</c> (chunked) vẫn bị <see cref="RequestSizeLimitAttribute"/> chặn khi đọc.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    private sealed class RejectOversizedXmlUploadAttribute : Attribute, IResourceFilter
    {
        public void OnResourceExecuting(ResourceExecutingContext context)
        {
            if (context.HttpContext.Request.ContentLength > RegistrationXmlService.MaxRequestBytes)
            {
                throw RegistrationXmlService.FileTooLarge();
            }
        }

        public void OnResourceExecuted(ResourceExecutedContext context)
        {
        }
    }
}
