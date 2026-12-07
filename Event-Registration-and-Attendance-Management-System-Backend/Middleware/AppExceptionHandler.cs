using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SEvent.Common.Errors;

namespace SEvent.Middleware;

/// <summary>
/// Đổi exception thành ProblemDetails (api-contract.md mục 1.4, NFR-05). Không trả stack trace ra ngoài.
/// </summary>
public sealed partial class AppExceptionHandler(IProblemDetailsService problemDetails, ILogger<AppExceptionHandler> logger)
    : IExceptionHandler
{
    // SQL Server: 2601/2627 trùng unique, 547 vi phạm FK hoặc CHECK
    private static readonly int[] ConstraintErrorNumbers = [2601, 2627, 547];

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        var problem = exception switch
        {
            AppException app => new ProblemDetails
            {
                Status = app.Status,
                Title = app.Message,
                Extensions = { ["code"] = app.Code, ["errors"] = app.Errors },
            },
            // Lưới an toàn khi service chưa kiểm tra trùng/đang dùng trước khi ghi (CONTRIBUTING mục 7)
            DbUpdateException { InnerException: SqlException sql } when ConstraintErrorNumbers.Contains(sql.Number) => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Dữ liệu bị trùng hoặc đang được sử dụng.",
                Extensions = { ["code"] = ErrorCodes.Conflict },
            },
            BadHttpRequestException bad => new ProblemDetails
            {
                Status = bad.StatusCode,
                Title = "Yêu cầu không hợp lệ.",
            },
            _ => null,
        };

        if (problem is null)
        {
            LogUnhandled(logger, exception);
            problem = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Đã có lỗi xảy ra, vui lòng thử lại sau.",
                Extensions = { ["code"] = ErrorCodes.InternalError },
            };
        }

        httpContext.Response.StatusCode = problem.Status!.Value;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
            Exception = exception,
        });
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Unhandled exception")]
    private static partial void LogUnhandled(ILogger logger, Exception exception);
}
