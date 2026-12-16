using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SEvent.Common.Errors;
using SEvent.Services.Xml;

namespace SEvent.Middleware;

/// <summary>
/// BR-56, #184: chạy trước model binding, request vượt <see cref="RegistrationXmlService.MaxRequestBytes"/> trả
/// <c>400 XML_INVALID</c> như FR-OR-14 2a. <c>Content-Length</c> đã vượt thì chặn ngay, không nhận file. Request không có
/// <c>Content-Length</c> (chunked) bị <see cref="RequestSizeLimitAttribute"/> (Kestrel ném <c>413</c>) hoặc
/// <see cref="RequestFormLimitsAttribute"/> cắt khi đọc form; filter tự đọc form để đổi các lỗi đó thành lỗi XML,
/// thay vì để model binding trả <c>VALIDATION_FAILED</c>.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class RejectOversizedXmlUploadAttribute : Attribute, IAsyncResourceFilter
{
    public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(next);

        var request = context.HttpContext.Request;
        if (request.ContentLength > RegistrationXmlService.MaxRequestBytes)
        {
            throw RegistrationXmlService.FileTooLarge();
        }

        if (request.HasFormContentType)
        {
            try
            {
                // Form đọc xong được cache, model binding dùng lại, không đọc body lần 2
                await request.ReadFormAsync(context.HttpContext.RequestAborted);
            }
            catch (BadHttpRequestException ex) when (ex.StatusCode == StatusCodes.Status413PayloadTooLarge)
            {
                throw RegistrationXmlService.FileTooLarge();
            }
            catch (InvalidDataException ex)
            {
                // ASP.NET Core không có kiểu riêng cho lỗi vượt MultipartBodyLengthLimit, chỉ phân biệt được qua message
                if (ex.Message.StartsWith("Multipart body length limit", StringComparison.Ordinal))
                {
                    throw RegistrationXmlService.FileTooLarge();
                }

                // Multipart hỏng: giữ mã lỗi như khi model binding tự đọc form
                throw new AppException(ErrorCodes.ValidationFailed, "Dữ liệu không hợp lệ.",
                    new Dictionary<string, string[]> { ["file"] = ["Không đọc được file tải lên."] });
            }
        }

        await next();
    }
}
