using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SEvent.Services.Xml;

namespace SEvent.Middleware;

/// <summary>
/// BR-56, #184: chạy trước model binding: <c>Content-Length</c> đã vượt giới hạn thì trả lỗi XML ngay, không nhận file.
/// Request không có <c>Content-Length</c> (chunked) vẫn bị <see cref="RequestSizeLimitAttribute"/> chặn khi đọc.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class RejectOversizedXmlUploadAttribute : Attribute, IResourceFilter
{
    public void OnResourceExecuting(ResourceExecutingContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (context.HttpContext.Request.ContentLength > RegistrationXmlService.MaxRequestBytes)
        {
            throw RegistrationXmlService.FileTooLarge();
        }
    }

    public void OnResourceExecuted(ResourceExecutedContext context)
    {
    }
}
