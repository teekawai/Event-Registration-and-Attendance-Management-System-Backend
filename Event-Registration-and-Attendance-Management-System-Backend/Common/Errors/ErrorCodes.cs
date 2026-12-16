namespace SEvent.Common.Errors;

/// <summary>Mã lỗi trả trong trường <c>code</c> của ProblemDetails (api-contract.md mục 1.4).</summary>
public static class ErrorCodes
{
    public const string ValidationFailed = "VALIDATION_FAILED";
    public const string XmlInvalid = "XML_INVALID";
    public const string Unauthorized = "UNAUTHORIZED";
    public const string InvalidCredentials = "INVALID_CREDENTIALS";
    public const string Forbidden = "FORBIDDEN";
    public const string NotFound = "NOT_FOUND";
    public const string Conflict = "CONFLICT";
    public const string AlreadyRegistered = "ALREADY_REGISTERED";
    public const string ScheduleConflict = "SCHEDULE_CONFLICT";
    public const string InvalidState = "INVALID_STATE";
    public const string RegistrationClosed = "REGISTRATION_CLOSED";
    public const string CheckinNotAllowed = "CHECKIN_NOT_ALLOWED";
    public const string TooManyRequests = "TOO_MANY_REQUESTS";
    public const string InternalError = "INTERNAL_ERROR";

    private static readonly Dictionary<string, int> StatusByCode = new(StringComparer.Ordinal)
    {
        [ValidationFailed] = StatusCodes.Status400BadRequest,
        [XmlInvalid] = StatusCodes.Status400BadRequest,
        [Unauthorized] = StatusCodes.Status401Unauthorized,
        [InvalidCredentials] = StatusCodes.Status401Unauthorized,
        [Forbidden] = StatusCodes.Status403Forbidden,
        [NotFound] = StatusCodes.Status404NotFound,
        [Conflict] = StatusCodes.Status409Conflict,
        [AlreadyRegistered] = StatusCodes.Status409Conflict,
        [ScheduleConflict] = StatusCodes.Status409Conflict,
        [InvalidState] = StatusCodes.Status422UnprocessableEntity,
        [RegistrationClosed] = StatusCodes.Status422UnprocessableEntity,
        [CheckinNotAllowed] = StatusCodes.Status422UnprocessableEntity,
        [TooManyRequests] = StatusCodes.Status429TooManyRequests,
        [InternalError] = StatusCodes.Status500InternalServerError,
    };

    /// <summary>Mã HTTP của một mã lỗi. Mã chưa khai báo là lỗi lập trình nên coi như 500.</summary>
    public static int StatusOf(string code) =>
        StatusByCode.TryGetValue(code, out var status) ? status : StatusCodes.Status500InternalServerError;

    /// <summary>Mã lỗi mặc định cho response lỗi không do <see cref="AppException"/> tạo ra (401 của JWT, 404 route...).</summary>
    public static string ForStatus(int status) => status switch
    {
        StatusCodes.Status400BadRequest => ValidationFailed,
        StatusCodes.Status401Unauthorized => Unauthorized,
        StatusCodes.Status403Forbidden => Forbidden,
        StatusCodes.Status404NotFound => NotFound,
        StatusCodes.Status409Conflict => Conflict,
        StatusCodes.Status422UnprocessableEntity => InvalidState,
        StatusCodes.Status429TooManyRequests => TooManyRequests,
        _ => InternalError,
    };
}
