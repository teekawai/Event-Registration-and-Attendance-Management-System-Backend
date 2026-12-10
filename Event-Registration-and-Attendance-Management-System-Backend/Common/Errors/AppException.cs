namespace SEvent.Common.Errors;

/// <summary>
/// Lỗi nghiệp vụ. Middleware đổi thành ProblemDetails: <c>status</c> theo <see cref="ErrorCodes.StatusOf"/>,
/// <c>title</c> là <see cref="Exception.Message"/> (tiếng Việt, hiển thị được cho người dùng).
/// </summary>
public class AppException : Exception
{
    public AppException(string code, string message, IDictionary<string, string[]>? errors = null)
        : base(message)
    {
        Code = code;
        Errors = errors;
    }

    public AppException()
        : this(ErrorCodes.InternalError, "Đã có lỗi xảy ra.")
    {
    }

    public AppException(string message)
        : this(ErrorCodes.InternalError, message)
    {
    }

    public AppException(string message, Exception innerException)
        : base(message, innerException)
    {
        Code = ErrorCodes.InternalError;
    }

    public string Code { get; }

    public int Status => ErrorCodes.StatusOf(Code);

    /// <summary>Lỗi gắn với trường, key là tên trường camelCase.</summary>
    public IDictionary<string, string[]>? Errors { get; }

    /// <summary>Trường bổ sung của ProblemDetails ngoài <c>code</c>/<c>errors</c> (ví dụ <c>stage</c> khi nhập XML, FR-OR-14).</summary>
    public IReadOnlyDictionary<string, object?>? Extra { get; init; }

    public static AppException NotFound(string message) => new(ErrorCodes.NotFound, message);

    public static AppException Forbidden(string message = "Bạn không có quyền thực hiện thao tác này.") =>
        new(ErrorCodes.Forbidden, message);

    public static AppException Conflict(string message, string? field = null) =>
        new(ErrorCodes.Conflict, message, field is null ? null : new Dictionary<string, string[]> { [field] = [message] });
}
