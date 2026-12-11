namespace SolverUno;

/// <summary>Settings for <see cref="SolverUnoClient"/>.</summary>
public sealed class SolverUnoOptions
{
    /// <summary>API key. When null or blank, the <c>SOLVER_UNO_KEY</c> environment variable is used.</summary>
    public string? ApiKey { get; set; }

    /// <summary>API base URL. Must be https, or http on localhost / 127.0.0.1 / [::1].</summary>
    public Uri BaseUrl { get; set; } = SolverUnoClient.DefaultBaseUrl;

    /// <summary>Per attempt, connect plus full response. Sized for <c>wait</c> = 120 s plus margin.</summary>
    public TimeSpan Timeout { get; set; } = SolverUnoClient.DefaultTimeout;

    /// <summary>Retries after the first attempt (so up to <c>MaxRetries + 1</c> attempts). 0 disables retries.</summary>
    public int MaxRetries { get; set; } = SolverUnoClient.DefaultMaxRetries;

    /// <summary>Never shows the key.</summary>
    public override string ToString() =>
        $"SolverUnoOptions {{ ApiKey = {(ApiKey is null ? "null" : "***")}, BaseUrl = {BaseUrl}, Timeout = {Timeout}, MaxRetries = {MaxRetries} }}";
}

/// <summary>Per-call options for <see cref="SolverUnoClient.SolveAsync"/>.</summary>
public sealed record SolveOptions
{
    /// <summary>Seconds the server keeps the request open (1..120). Null leaves the server default.</summary>
    public int? Wait { get; init; }

    /// <summary>
    /// Key that makes the solve safe to repeat (1..128 printable ASCII). Null generates a random UUID per call;
    /// the same key is sent on every retry of that call.
    /// </summary>
    public string? IdempotencyKey { get; init; }
}
