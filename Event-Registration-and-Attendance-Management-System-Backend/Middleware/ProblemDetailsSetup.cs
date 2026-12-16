using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SEvent.Common.Errors;

namespace SEvent.Middleware;

/// <summary>Cấu hình format lỗi chung (api-contract.md mục 1.4) cho mọi response lỗi.</summary>
public static class ProblemDetailsSetup
{
    private const string ValidationTitle = "Dữ liệu không hợp lệ.";
    private const string FormatError = "Giá trị không đúng định dạng.";

    public static IServiceCollection AddAppProblemDetails(this IServiceCollection services)
    {
        services.AddProblemDetails(options => options.CustomizeProblemDetails = Customize);
        services.AddExceptionHandler<AppExceptionHandler>();

        // Lỗi DataAnnotations/JSON của [ApiController] → 400 VALIDATION_FAILED, key camelCase
        services.Configure<ApiBehaviorOptions>(options => options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(e => e.Value is { Errors.Count: > 0 })
                .GroupBy(e => ToFieldName(e.Key))
                .ToDictionary(
                    g => g.Key,
                    g => g.SelectMany(e => e.Value!.Errors)
                        .Select(err => IsFrameworkMessage(err) ? FormatError : err.ErrorMessage)
                        .Distinct()
                        .ToArray());

            var problem = new ValidationProblemDetails(errors)
            {
                Status = StatusCodes.Status400BadRequest,
                Title = ValidationTitle,
                Detail = "Một hoặc nhiều trường không hợp lệ.",
                Instance = context.HttpContext.Request.Path,
            };
            problem.Extensions["code"] = ErrorCodes.ValidationFailed;
            Customize(new ProblemDetailsContext { HttpContext = context.HttpContext, ProblemDetails = problem });

            return new BadRequestObjectResult(problem) { ContentTypes = { "application/problem+json" } };
        });

        return services;
    }

    private static void Customize(ProblemDetailsContext context)
    {
        var problem = context.ProblemDetails;
        var status = problem.Status ?? context.HttpContext.Response.StatusCode;
        problem.Status = status;
        problem.Instance ??= context.HttpContext.Request.Path;

        // Response lỗi không do AppException tạo ra (401 của JWT, 404 route, 405...) chưa có code/title tiếng Việt
        if (!problem.Extensions.ContainsKey("code"))
        {
            problem.Extensions["code"] = ErrorCodes.ForStatus(status);
            problem.Title = DefaultTitle(status);
        }

        if (problem is not ValidationProblemDetails)
        {
            problem.Extensions.TryAdd("errors", null);
        }

        problem.Extensions["traceId"] = Activity.Current?.Id ?? context.HttpContext.TraceIdentifier;
    }

    private static string DefaultTitle(int status) => status switch
    {
        StatusCodes.Status400BadRequest => "Yêu cầu không hợp lệ.",
        StatusCodes.Status401Unauthorized => "Bạn cần đăng nhập để tiếp tục.",
        StatusCodes.Status403Forbidden => "Bạn không có quyền thực hiện thao tác này.",
        StatusCodes.Status404NotFound => "Không tìm thấy tài nguyên.",
        StatusCodes.Status405MethodNotAllowed => "Phương thức không được hỗ trợ.",
        StatusCodes.Status415UnsupportedMediaType => "Định dạng dữ liệu không được hỗ trợ.",
        StatusCodes.Status429TooManyRequests => "Bạn thao tác quá nhanh, vui lòng thử lại sau ít phút.",
        _ => "Đã có lỗi xảy ra, vui lòng thử lại sau.",
    };

    // "Password" → "password", "$.startAt" → "startAt", "Items[0].Name" → "items[0].name"
    private static string ToFieldName(string key)
    {
        var trimmed = key.StartsWith("$.", StringComparison.Ordinal) ? key[2..] : key.TrimStart('$');
        if (trimmed.Length == 0)
        {
            return "body";
        }

        return string.Join('.', trimmed.Split('.').Select(part => part.Length == 0 ? part : char.ToLowerInvariant(part[0]) + part[1..]));
    }

    // Lỗi do framework sinh (JSON sai kiểu, thiếu body) có thông báo tiếng Anh: thay bằng câu tiếng Việt
    private static bool IsFrameworkMessage(Microsoft.AspNetCore.Mvc.ModelBinding.ModelError error) =>
        error.Exception is not null || string.IsNullOrEmpty(error.ErrorMessage) || error.ErrorMessage.StartsWith("The ", StringComparison.Ordinal)
        || error.ErrorMessage.StartsWith("A non-empty request body", StringComparison.Ordinal);
}
