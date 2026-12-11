namespace SolverUno;

/// <summary>Base class of every exception thrown by the SDK.</summary>
public class SolverUnoException : Exception
{
    public SolverUnoException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}

/// <summary>Invalid configuration or argument, detected before any request is sent.</summary>
public sealed class ConfigurationException : SolverUnoException
{
    public ConfigurationException(string message)
        : base(message)
    {
    }
}

/// <summary>One invalid parameter reported with <c>VALIDATION_FAILED</c>.</summary>
public sealed record FieldError(
    [property: System.Text.Json.Serialization.JsonPropertyName("field")] string Field,
    [property: System.Text.Json.Serialization.JsonPropertyName("message")] string Message);

/// <summary>The API answered with a non-2xx status.</summary>
public class ApiException : SolverUnoException
{
    internal ApiException(ApiErrorData data)
        : base(FormatMessage(data))
    {
        StatusCode = data.StatusCode;
        Code = data.Code;
        ErrorMessage = data.Message;
        RequestId = data.RequestId;
        Docs = data.Docs;
        Fields = data.Fields;
        RetryAfter = data.RetryAfter;
        Body = data.Body;
        IdempotencyKey = data.IdempotencyKey;
    }

    /// <summary>HTTP status code.</summary>
    public int StatusCode { get; }

    /// <summary>Stable error code such as <c>KEY_INVALID</c>; null when the body carried none.</summary>
    public string? Code { get; }

    /// <summary>Human readable message from the API. Do not parse it.</summary>
    public string? ErrorMessage { get; }

    /// <summary>Request id (body <c>requestId</c>, else the <c>X-Request-Id</c> header).</summary>
    public string? RequestId { get; }

    /// <summary>Link to the documentation of the error code.</summary>
    public string? Docs { get; }

    /// <summary>Invalid parameters, with <c>VALIDATION_FAILED</c>; empty otherwise.</summary>
    public IReadOnlyList<FieldError> Fields { get; }

    /// <summary>The <c>Retry-After</c> header, when the API sent one in seconds.</summary>
    public TimeSpan? RetryAfter { get; }

    /// <summary>The raw response body.</summary>
    public string Body { get; }

    /// <summary>The idempotency key of the failed <c>SolveAsync</c> call; null for other methods.</summary>
    public string? IdempotencyKey { get; }

    internal static string FormatMessage(ApiErrorData data)
    {
        var text = data.StatusCode.ToString(System.Globalization.CultureInfo.InvariantCulture);
        if (data.Code is not null)
        {
            text += " " + data.Code;
        }

        if (!string.IsNullOrEmpty(data.Message))
        {
            text += ": " + data.Message;
        }

        if (data.RequestId is not null)
        {
            text += " (request " + data.RequestId + ")";
        }

        return text;
    }
}

/// <summary>400: a parameter is missing or invalid; see <see cref="ApiException.Fields"/>.</summary>
public sealed class ValidationException : ApiException
{
    internal ValidationException(ApiErrorData data) : base(data) { }
}

/// <summary>401: the API key is invalid, revoked or expired.</summary>
public sealed class AuthenticationException : ApiException
{
    internal AuthenticationException(ApiErrorData data) : base(data) { }
}

/// <summary>402: the balance is empty or the key budget is used up.</summary>
public sealed class InsufficientFundsException : ApiException
{
    internal InsufficientFundsException(ApiErrorData data) : base(data) { }
}

/// <summary>403: IP not allowed, scope missing or captcha type disabled.</summary>
public sealed class PermissionDeniedException : ApiException
{
    internal PermissionDeniedException(ApiErrorData data) : base(data) { }
}

/// <summary>404: the task does not exist.</summary>
public sealed class NotFoundException : ApiException
{
    internal NotFoundException(ApiErrorData data) : base(data) { }
}

/// <summary>429: rate limit or daily limit reached.</summary>
public sealed class RateLimitException : ApiException
{
    internal RateLimitException(ApiErrorData data) : base(data) { }
}

/// <summary>5xx: server error, no provider available or maintenance.</summary>
public sealed class ServerException : ApiException
{
    internal ServerException(ApiErrorData data) : base(data) { }
}

/// <summary>The solve finished with <c>status: failed</c>. Failed tasks are not charged.</summary>
public sealed class TaskFailedException : SolverUnoException
{
    internal TaskFailedException(SolverTask task, string idempotencyKey)
        : base("task " + task.Id + " failed: " + (task.Error?.Code ?? "UNKNOWN")
            + (string.IsNullOrEmpty(task.Error?.Message) ? string.Empty : ": " + task.Error!.Message))
    {
        Task = task;
        Code = task.Error?.Code;
        ErrorMessage = task.Error?.Message;
        IdempotencyKey = idempotencyKey;
    }

    /// <summary>The failed task.</summary>
    public SolverTask Task { get; }

    /// <summary>Error code of the task, typically <c>TASK_TIMEOUT</c> or <c>NO_PROVIDER</c>.</summary>
    public string? Code { get; }

    /// <summary>Human readable message from the API.</summary>
    public string? ErrorMessage { get; }

    /// <summary>The idempotency key of the solve call.</summary>
    public string IdempotencyKey { get; }
}

/// <summary>DNS, connection, TLS or reset failure, or the per-attempt timeout elapsed.</summary>
public sealed class NetworkException : SolverUnoException
{
    internal NetworkException(string message, bool isTimeout, Exception? innerException, string? idempotencyKey)
        : base(message, innerException)
    {
        IsTimeout = isTimeout;
        IdempotencyKey = idempotencyKey;
    }

    /// <summary>True when the attempt timed out.</summary>
    public bool IsTimeout { get; }

    /// <summary>The idempotency key of the failed <c>SolveAsync</c> call; null for other methods.</summary>
    public string? IdempotencyKey { get; }
}

internal sealed record ApiErrorData(
    int StatusCode,
    string? Code,
    string? Message,
    string? RequestId,
    string? Docs,
    IReadOnlyList<FieldError> Fields,
    TimeSpan? RetryAfter,
    string Body,
    string? IdempotencyKey);
