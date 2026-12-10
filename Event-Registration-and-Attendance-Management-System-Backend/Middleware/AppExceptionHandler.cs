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
            DbUpdateException { InnerException: SqlException sql }
                when DbConflictClassifier.ConflictTitle(sql.Number, sql.Message) is { } title => new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = title,
                    Extensions = { ["code"] = ErrorCodes.Conflict },
                },
            BadHttpRequestException bad => new ProblemDetails
            {
                Status = bad.StatusCode,
                Title = "Yêu cầu không hợp lệ.",
            },
            _ => null,
        };

        if (exception is AppException { Extra: { } extra } && problem is not null)
        {
            foreach (var (key, value) in extra)
            {
                problem.Extensions[key] = value;
            }
        }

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
