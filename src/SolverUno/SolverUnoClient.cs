using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace SolverUno;

/// <summary>
/// Client for the solver.uno API. Thread-safe; create one and reuse it.
/// Disposing it disposes only an <see cref="HttpClient"/> it created itself.
/// </summary>
public sealed class SolverUnoClient : IDisposable
{
    /// <summary>SDK version.</summary>
    public const string Version = "0.1.0";

    /// <summary>Environment variable read when no key is given.</summary>
    public const string ApiKeyEnvironmentVariable = "SOLVER_UNO_KEY";

    public static readonly Uri DefaultBaseUrl = new("https://api.solver.uno");
    public static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(130);
    public const int DefaultMaxRetries = 3;

    private const string UserAgent = "solveruno-dotnet/" + Version;
    private static readonly TimeSpan MaxRetryAfter = TimeSpan.FromSeconds(60);

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        // The body is JSON over HTTP, not HTML: keep '+' (Base64) and '&' (URLs) unescaped.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private readonly HttpClient _http;
    private readonly bool _ownsHttp;
    private readonly string _apiKey;
    private readonly TimeSpan _timeout;
    private readonly int _maxRetries;

    /// <summary>Creates a client. Throws <see cref="ConfigurationException"/> for a missing key or bad settings.</summary>
    /// <param name="options">Settings; null uses the defaults and <c>SOLVER_UNO_KEY</c>.</param>
    /// <param name="httpClient">Optional shared HttpClient (for example from IHttpClientFactory). Not disposed by this client.
    /// Its <see cref="HttpClient.Timeout"/> must be <see cref="System.Threading.Timeout.InfiniteTimeSpan"/> or at least <see cref="SolverUnoOptions.Timeout"/>.</param>
    public SolverUnoClient(SolverUnoOptions? options = null, HttpClient? httpClient = null)
    {
        options ??= new SolverUnoOptions();

        var key = options.ApiKey?.Trim();
        if (string.IsNullOrEmpty(key))
        {
            key = Environment.GetEnvironmentVariable(ApiKeyEnvironmentVariable)?.Trim();
        }

        if (string.IsNullOrEmpty(key))
        {
            throw new ConfigurationException(
                "No API key: pass SolverUnoOptions.ApiKey or set the " + ApiKeyEnvironmentVariable + " environment variable.");
        }

        if (options.Timeout <= TimeSpan.Zero)
        {
            throw new ConfigurationException("Timeout must be positive.");
        }

        if (options.MaxRetries < 0)
        {
            throw new ConfigurationException("MaxRetries must not be negative.");
        }

        _apiKey = key;
        BaseUrl = ValidateBaseUrl(options.BaseUrl);
        _timeout = options.Timeout;
        _maxRetries = options.MaxRetries;

        if (httpClient is null)
        {
            _http = new HttpClient(new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromMinutes(5) })
            {
                // The per-attempt timeout is enforced by this client.
                Timeout = System.Threading.Timeout.InfiniteTimeSpan,
            };
            _ownsHttp = true;
        }
        else
        {
            // A shorter HttpClient.Timeout would cut a long solve before the SDK timeout and misreport it.
            if (httpClient.Timeout != System.Threading.Timeout.InfiniteTimeSpan && httpClient.Timeout < _timeout)
            {
                throw new ConfigurationException("HttpClient.Timeout must be InfiniteTimeSpan or at least the SDK timeout.");
            }

            _http = httpClient;
        }
    }

    /// <summary>The base URL in use, without a trailing slash.</summary>
    public string BaseUrl { get; }

    // Test hooks: the delay before a retry and the jitter source.
    internal Func<TimeSpan, CancellationToken, Task> Sleep { get; set; } = Task.Delay;

    internal Func<double> NextJitter { get; set; } = Random.Shared.NextDouble;

    /// <summary>
    /// Solves one captcha. The request stays open until the task is finished (up to 120 s).
    /// Throws <see cref="TaskFailedException"/> when the task failed (not charged).
    /// </summary>
    public async Task<SolverTask> SolveAsync(
        TaskRequest request,
        SolveOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (string.IsNullOrWhiteSpace(request.Type))
        {
            throw new ConfigurationException("The task type must not be empty.");
        }

        var wait = options?.Wait;
        if (wait is < 1 or > 120)
        {
            throw new ConfigurationException("Wait must be between 1 and 120 seconds.");
        }

        var idempotencyKey = options?.IdempotencyKey;
        if (idempotencyKey is null)
        {
            idempotencyKey = Guid.NewGuid().ToString();
        }
        else if (idempotencyKey.Length is < 1 or > 128 || idempotencyKey.Any(c => c < 0x20 || c > 0x7E))
        {
            throw new ConfigurationException("The idempotency key must be 1 to 128 printable ASCII characters.");
        }

        var query = wait is null ? null : "wait=" + wait.Value.ToString(CultureInfo.InvariantCulture);
        var text = await SendAsync(
            HttpMethod.Post, "/v1/solve", query, SerializeTask(request), true, idempotencyKey, cancellationToken)
            .ConfigureAwait(false);

        var task = Decode<SolverTask>(text);
        if (task.Status == "failed")
        {
            throw new TaskFailedException(task, idempotencyKey);
        }

        return task;
    }

    /// <summary>Reads a task in any status; a failed task is returned, not thrown.</summary>
    public async Task<SolverTask> GetTaskAsync(string taskId, CancellationToken cancellationToken = default)
    {
        var text = await SendAsync(
            HttpMethod.Get, "/v1/tasks/" + EscapeId(taskId), null, null, true, null, cancellationToken)
            .ConfigureAwait(false);
        return Decode<SolverTask>(text);
    }

    /// <summary>Reports whether the site accepted the solution. Repeats keep the first verdict.</summary>
    public async Task ReportTaskAsync(string taskId, Verdict verdict, CancellationToken cancellationToken = default)
    {
        var wire = verdict switch
        {
            Verdict.Good => "good",
            Verdict.Incorrect => "incorrect",
            _ => throw new ConfigurationException("Verdict must be Good or Incorrect."),
        };
        var path = "/v1/tasks/" + EscapeId(taskId) + "/report";
        await SendAsync(HttpMethod.Post, path, null, "{\"verdict\":\"" + wire + "\"}", true, null, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>Available balance after open reservations.</summary>
    public async Task<Balance> GetBalanceAsync(CancellationToken cancellationToken = default)
    {
        var text = await SendAsync(HttpMethod.Get, "/v1/balance", null, null, true, null, cancellationToken)
            .ConfigureAwait(false);
        return Decode<Balance>(text);
    }

    /// <summary>Usage for an inclusive UTC date range of at most 90 days.</summary>
    /// <param name="groupBy"><c>day</c>, <c>type</c> or <c>key</c>; null for the server default.</param>
    public async Task<Usage> GetUsageAsync(
        DateOnly from,
        DateOnly to,
        string? groupBy = null,
        CancellationToken cancellationToken = default)
    {
        var query = "from=" + from.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            + "&to=" + to.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        if (!string.IsNullOrEmpty(groupBy))
        {
            query += "&groupBy=" + Uri.EscapeDataString(groupBy);
        }

        var text = await SendAsync(HttpMethod.Get, "/v1/usage", query, null, true, null, cancellationToken)
            .ConfigureAwait(false);
        return Decode<Usage>(text);
    }

    /// <summary>The public plan catalogue. Sent without the API key.</summary>
    public async Task<PublicPlans> GetPublicPlansAsync(CancellationToken cancellationToken = default)
    {
        var text = await SendAsync(HttpMethod.Get, "/v1/public/plans", null, null, false, null, cancellationToken)
            .ConfigureAwait(false);
        return Decode<PublicPlans>(text);
    }

    public void Dispose()
    {
        if (_ownsHttp)
        {
            _http.Dispose();
        }
    }

    internal static string SerializeTask(TaskRequest request)
    {
        var body = new Dictionary<string, object?> { ["type"] = request.Type };
        foreach (var (name, value) in request.ToParams())
        {
            if (value is not null && name != "type")
            {
                body[name] = value;
            }
        }

        return JsonSerializer.Serialize(body, JsonOptions);
    }

    private static string ValidateBaseUrl(Uri? url)
    {
        if (url is null || !url.IsAbsoluteUri)
        {
            throw new ConfigurationException("BaseUrl must be an absolute URL.");
        }

        var local = url.Host is "localhost" or "127.0.0.1" or "[::1]";
        if (url.Scheme != Uri.UriSchemeHttps && !(url.Scheme == Uri.UriSchemeHttp && local))
        {
            // The key must never travel in clear text.
            throw new ConfigurationException("BaseUrl must use https (http is allowed only for localhost).");
        }

        return url.AbsoluteUri.TrimEnd('/');
    }

    private static string EscapeId(string taskId)
    {
        if (string.IsNullOrWhiteSpace(taskId))
        {
            throw new ConfigurationException("The task id must not be empty.");
        }

        return Uri.EscapeDataString(taskId);
    }

    private static T Decode<T>(string text)
        where T : class
    {
        try
        {
            return JsonSerializer.Deserialize<T>(text, JsonOptions)
                ?? throw new SolverUnoException("Unexpected response from the API: empty JSON.");
        }
        catch (JsonException e)
        {
            throw new SolverUnoException("Unexpected response from the API: " + e.Message, e);
        }
    }

    private async Task<string> SendAsync(
        HttpMethod method,
        string path,
        string? query,
        string? jsonBody,
        bool authenticate,
        string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        var url = BaseUrl + path + (query is null ? string.Empty : "?" + query);
        for (var attempt = 0; ; attempt++)
        {
            SolverUnoException error;
            var retryable = true;
            TimeSpan? retryAfter = null;
            try
            {
                return await AttemptAsync(method, url, jsonBody, authenticate, idempotencyKey, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (ApiException e)
            {
                error = e;
                retryAfter = e.RetryAfter;
                retryable = e.StatusCode switch
                {
                    429 => e.Code != ErrorCodes.DailyLimitReached,
                    500 or 502 or 503 or 504 => true,
                    _ => false,
                };
            }
            catch (NetworkException e)
            {
                error = e;
            }

            if (!retryable || attempt >= _maxRetries || retryAfter > MaxRetryAfter)
            {
                throw error;
            }

            var delay = retryAfter ?? TimeSpan.FromSeconds(Math.Min(1 << Math.Min(attempt, 4), 16));
            await Sleep(delay + (delay * NextJitter()), cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<string> AttemptAsync(
        HttpMethod method,
        string url,
        string? jsonBody,
        bool authenticate,
        string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, url);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Headers.TryAddWithoutValidation("User-Agent", UserAgent);
        if (authenticate)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        }

        if (idempotencyKey is not null)
        {
            request.Headers.TryAddWithoutValidation("Idempotency-Key", idempotencyKey);
        }

        if (jsonBody is not null)
        {
            request.Content = new ByteArrayContent(Encoding.UTF8.GetBytes(jsonBody));
            request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        }

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(_timeout);

        try
        {
            using var response = await _http.SendAsync(request, timeout.Token).ConfigureAwait(false);
            var text = await response.Content.ReadAsStringAsync(timeout.Token).ConfigureAwait(false);
            var status = (int)response.StatusCode;
            if (status is >= 200 and < 300)
            {
                return text;
            }

            throw CreateApiException(status, text, response, idempotencyKey);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (OperationCanceledException e)
        {
            throw new NetworkException(
                "The request timed out after " + _timeout.TotalSeconds.ToString(CultureInfo.InvariantCulture) + " s.",
                true,
                e,
                idempotencyKey);
        }
        catch (Exception e) when (e is HttpRequestException or IOException)
        {
            throw new NetworkException("Network error: " + e.Message, false, e, idempotencyKey);
        }
    }

    private static ApiException CreateApiException(int status, string body, HttpResponseMessage response, string? idempotencyKey)
    {
        string? code = null, message = null, docs = null, requestId = null;
        var fields = new List<FieldError>();
        try
        {
            using var document = JsonDocument.Parse(body);
            if (document.RootElement.ValueKind == JsonValueKind.Object
                && document.RootElement.TryGetProperty("error", out var error)
                && error.ValueKind == JsonValueKind.Object)
            {
                code = ReadString(error, "code");
                message = ReadString(error, "message");
                docs = ReadString(error, "docs");
                requestId = ReadString(error, "requestId");
                if (error.TryGetProperty("fields", out var list) && list.ValueKind == JsonValueKind.Array)
                {
                    foreach (var item in list.EnumerateArray())
                    {
                        if (item.ValueKind == JsonValueKind.Object)
                        {
                            fields.Add(new FieldError(ReadString(item, "field") ?? string.Empty, ReadString(item, "message") ?? string.Empty));
                        }
                    }
                }
            }
        }
        catch (JsonException)
        {
            // Not JSON (for example an HTML page from a proxy); the raw text stays in Body.
        }

        if (requestId is null && response.Headers.TryGetValues("X-Request-Id", out var ids))
        {
            requestId = ids.FirstOrDefault();
        }

        message ??= response.ReasonPhrase;
        var retryAfter = response.Headers.RetryAfter?.Delta;
        if (retryAfter < TimeSpan.Zero)
        {
            retryAfter = null;
        }

        var data = new ApiErrorData(status, code, message, requestId, docs, fields, retryAfter, body, idempotencyKey);
        return status switch
        {
            400 => new ValidationException(data),
            401 => new AuthenticationException(data),
            402 => new InsufficientFundsException(data),
            403 => new PermissionDeniedException(data),
            404 => new NotFoundException(data),
            429 => new RateLimitException(data),
            >= 500 and < 600 => new ServerException(data),
            _ => new ApiException(data),
        };
    }

    private static string? ReadString(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
}
