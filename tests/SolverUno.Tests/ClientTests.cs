using System.Diagnostics;
using System.Text.Json;
using SolverUno.Tasks;
using Xunit;

namespace SolverUno.Tests;

public sealed class ClientTests
{
    private static readonly Turnstile TurnstileRequest = new()
    {
        WebsiteUrl = "https://example.com/login",
        WebsiteKey = "0x4AAAAAAAXXXXXXXXXXXXXX",
    };

    private static SolverUnoClient NewClient(string baseUrl, int maxRetries = 3, TimeSpan? timeout = null) =>
        new(new SolverUnoOptions
        {
            ApiKey = Fixtures.Key,
            BaseUrl = new Uri(baseUrl),
            MaxRetries = maxRetries,
            Timeout = timeout ?? SolverUnoClient.DefaultTimeout,
        });

    private static void AssertUuidV4(string? value)
    {
        Assert.NotNull(value);
        Assert.True(Guid.TryParse(value, out _), value);
        Assert.Matches("^[0-9a-f]{8}-[0-9a-f]{4}-4[0-9a-f]{3}-[89ab][0-9a-f]{3}-[0-9a-f]{12}$", value);
    }

    [Fact]
    public async Task SolveSuccess()
    {
        using var server = new MockServer(Fixtures.Ok(Fixtures.TaskReady));
        using var client = NewClient(server.BaseUrl);

        var task = await client.SolveAsync(TurnstileRequest);

        var request = Assert.Single(server.Requests);
        Assert.Equal("POST", request.Method);
        Assert.Equal("/v1/solve", request.Path);
        Assert.Equal(string.Empty, request.Query);
        Assert.Equal("Bearer uno_test_example", request.Header("Authorization"));
        Assert.Equal("solveruno-dotnet/0.1.0", request.Header("User-Agent"));
        Assert.Equal("application/json", request.Header("Content-Type"));
        Assert.Equal("application/json", request.Header("Accept"));
        AssertUuidV4(request.Header("Idempotency-Key"));
        Assert.Equal(
            """{"type":"turnstile","websiteURL":"https://example.com/login","websiteKey":"0x4AAAAAAAXXXXXXXXXXXXXX"}""",
            request.Body);

        Assert.Equal("ready", task.Status);
        Assert.Equal("0193a5b2-7c41-7e2a-9f3d-5b8c1e6a4d20", task.Id);
        Assert.Equal("uno_test_9f2c41d07a8e4b6c93d15e0a7b2c8f64", task.Solution?.Token);
        Assert.Null(task.CostMilliCents);

        await client.SolveAsync(TurnstileRequest, new SolveOptions { Wait = 30 });
        Assert.Equal("wait=30", server.Requests[1].Query);
    }

    [Fact]
    public async Task SolveTaskFailed()
    {
        using var server = new MockServer(Fixtures.Ok(Fixtures.TaskFailed));
        using var client = NewClient(server.BaseUrl);

        var error = await Assert.ThrowsAsync<TaskFailedException>(() => client.SolveAsync(TurnstileRequest));

        Assert.Equal(ErrorCodes.TaskTimeout, error.Code);
        Assert.Equal("failed", error.Task.Status);
        Assert.Equal("0193a5b2-7c41-7e2a-9f3d-5b8c1e6a4d21", error.Task.Id);
        AssertUuidV4(error.IdempotencyKey);
        Assert.Single(server.Requests);
    }

    [Fact]
    public async Task AuthError()
    {
        using var server = new MockServer(Fixtures.Error(401, "KEY_INVALID", "req_test_1"));
        using var client = NewClient(server.BaseUrl);

        var error = await Assert.ThrowsAsync<AuthenticationException>(() => client.SolveAsync(TurnstileRequest));

        Assert.Equal(401, error.StatusCode);
        Assert.Equal(ErrorCodes.KeyInvalid, error.Code);
        Assert.Equal("req_test_1", error.RequestId);
        Assert.Equal("https://solver.uno/en/docs/errors#key_invalid", error.Docs);
        Assert.Contains("KEY_INVALID", error.Body);
        AssertUuidV4(error.IdempotencyKey);
        Assert.Single(server.Requests);
        Assert.DoesNotContain(Fixtures.Key, error.Message);
        Assert.DoesNotContain(Fixtures.Key, error.ToString());
        Assert.StartsWith("401 KEY_INVALID: ", error.Message);
        Assert.EndsWith("(request req_test_1)", error.Message);
    }

    [Fact]
    public async Task ValidationError()
    {
        using var server = new MockServer(Fixtures.Error(
            400, "VALIDATION_FAILED", "req_test_3", fields: """[{"field":"websiteKey","message":"is required"}]"""));
        using var client = NewClient(server.BaseUrl);

        var error = await Assert.ThrowsAsync<ValidationException>(() => client.SolveAsync(TurnstileRequest));

        Assert.Equal(ErrorCodes.ValidationFailed, error.Code);
        var field = Assert.Single(error.Fields);
        Assert.Equal(new FieldError("websiteKey", "is required"), field);
        Assert.Single(server.Requests);
    }

    [Fact]
    public async Task BalanceError()
    {
        using var server = new MockServer(Fixtures.Error(402, "BALANCE_INSUFFICIENT", "req_test_4"));
        using var client = NewClient(server.BaseUrl);

        var error = await Assert.ThrowsAsync<InsufficientFundsException>(() => client.SolveAsync(TurnstileRequest));

        Assert.Equal(ErrorCodes.BalanceInsufficient, error.Code);
        Assert.Single(server.Requests);
    }

    [Fact]
    public async Task RateLimitRetryAfter()
    {
        using var server = new MockServer(
            Fixtures.Error(429, "RATE_LIMITED", "req_test_5", retryAfter: "1"),
            Fixtures.Ok(Fixtures.TaskReady));
        using var client = NewClient(server.BaseUrl);

        var clock = Stopwatch.StartNew();
        var task = await client.SolveAsync(TurnstileRequest);
        clock.Stop();

        Assert.Equal("ready", task.Status);
        Assert.Equal(2, server.Requests.Count);
        Assert.True(clock.Elapsed >= TimeSpan.FromSeconds(1), clock.Elapsed.ToString());
        Assert.Equal(server.Requests[0].Header("Idempotency-Key"), server.Requests[1].Header("Idempotency-Key"));
    }

    [Fact]
    public async Task DailyLimitNotRetried()
    {
        using var server = new MockServer(Fixtures.Error(429, "DAILY_LIMIT_REACHED", "req_test_6", retryAfter: "1"));
        using var client = NewClient(server.BaseUrl);

        var error = await Assert.ThrowsAsync<RateLimitException>(() => client.SolveAsync(TurnstileRequest));

        Assert.Equal(ErrorCodes.DailyLimitReached, error.Code);
        Assert.Equal(TimeSpan.FromSeconds(1), error.RetryAfter);
        Assert.Single(server.Requests);
    }

    [Fact]
    public async Task ServerErrorExhausted()
    {
        using var server = new MockServer(Fixtures.Error(500, "INTERNAL_ERROR", "req_test_7"));
        using var client = NewClient(server.BaseUrl, maxRetries: 2);
        var delays = new List<TimeSpan>();
        client.Sleep = (delay, _) =>
        {
            delays.Add(delay);
            return Task.CompletedTask;
        };

        var error = await Assert.ThrowsAsync<ServerException>(() => client.SolveAsync(TurnstileRequest));

        Assert.Equal(ErrorCodes.InternalError, error.Code);
        Assert.Equal(3, server.Requests.Count);
        Assert.Equal(2, delays.Count);
        Assert.InRange(delays[0], TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(2));
        Assert.InRange(delays[1], TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(4));
    }

    [Fact]
    public async Task Timeout()
    {
        using var server = new MockServer(new MockResponse(200, Fixtures.TaskReady, Delay: TimeSpan.FromSeconds(2)));
        using var client = NewClient(server.BaseUrl, maxRetries: 0, timeout: TimeSpan.FromMilliseconds(500));

        var clock = Stopwatch.StartNew();
        var error = await Assert.ThrowsAsync<NetworkException>(() => client.SolveAsync(TurnstileRequest));
        clock.Stop();

        Assert.True(error.IsTimeout);
        AssertUuidV4(error.IdempotencyKey);
        Assert.True(clock.Elapsed < TimeSpan.FromSeconds(2), clock.Elapsed.ToString());
    }

    [Fact]
    public async Task IdempotencyKeyReuse()
    {
        using var server = new MockServer(
            (_, index) => index == 0
                ? Fixtures.Error(503, "NO_PROVIDER", "req_test_8", retryAfter: "0")
                : Fixtures.Ok(Fixtures.TaskReady));
        using var client = NewClient(server.BaseUrl);

        await client.SolveAsync(TurnstileRequest);
        Assert.Equal(2, server.Requests.Count);
        var first = server.Requests[0].Header("Idempotency-Key");
        AssertUuidV4(first);
        Assert.Equal(first, server.Requests[1].Header("Idempotency-Key"));

        await client.SolveAsync(TurnstileRequest);
        Assert.NotEqual(first, server.Requests[2].Header("Idempotency-Key"));

        await client.SolveAsync(TurnstileRequest, new SolveOptions { IdempotencyKey = "order-42" });
        Assert.Equal("order-42", server.Requests[3].Header("Idempotency-Key"));
    }

    [Fact]
    public async Task ConnectionRefused()
    {
        using var client = NewClient("http://127.0.0.1:" + MockServer.FreePort(), maxRetries: 0);

        var error = await Assert.ThrowsAsync<NetworkException>(() => client.GetBalanceAsync());

        Assert.False(error.IsTimeout);
        Assert.Null(error.IdempotencyKey);
    }

    [Fact]
    public async Task GetTask()
    {
        using var server = new MockServer((request, _) => request.Path.EndsWith("4d21", StringComparison.Ordinal)
            ? Fixtures.Ok(Fixtures.TaskFailed)
            : Fixtures.Error(404, "TASK_NOT_FOUND", "req_test_9"));
        using var client = NewClient(server.BaseUrl);

        var task = await client.GetTaskAsync("0193a5b2-7c41-7e2a-9f3d-5b8c1e6a4d21");
        Assert.Equal("failed", task.Status);
        Assert.Equal(ErrorCodes.TaskTimeout, task.Error?.Code);
        Assert.Equal("GET", server.Requests[0].Method);
        Assert.Equal("/v1/tasks/0193a5b2-7c41-7e2a-9f3d-5b8c1e6a4d21", server.Requests[0].Path);
        Assert.Null(server.Requests[0].Header("Idempotency-Key"));

        var error = await Assert.ThrowsAsync<NotFoundException>(
            () => client.GetTaskAsync("0193a5b2-7c41-7e2a-9f3d-000000000000"));
        Assert.Equal(ErrorCodes.TaskNotFound, error.Code);
    }

    [Fact]
    public async Task ReportTask()
    {
        using var server = new MockServer(new MockResponse(204));
        using var client = NewClient(server.BaseUrl);

        await client.ReportTaskAsync("0193a5b2-7c41-7e2a-9f3d-5b8c1e6a4d20", Verdict.Good);

        var request = Assert.Single(server.Requests);
        Assert.Equal("POST", request.Method);
        Assert.Equal("/v1/tasks/0193a5b2-7c41-7e2a-9f3d-5b8c1e6a4d20/report", request.Path);
        Assert.Equal("""{"verdict":"good"}""", request.Body);
        Assert.Equal("application/json", request.Header("Content-Type"));
    }

    [Fact]
    public async Task AccountAndPlans()
    {
        using var server = new MockServer((request, _) => request.Path switch
        {
            "/v1/balance" => Fixtures.Ok(Fixtures.Balance),
            "/v1/usage" => Fixtures.Ok(Fixtures.Usage),
            _ => Fixtures.Ok(Fixtures.Plans),
        });
        using var client = NewClient(server.BaseUrl);

        var balance = await client.GetBalanceAsync();
        Assert.Equal(1250000, balance.BalanceMilliCents);
        Assert.Equal("12.50", balance.BalanceUsd);
        Assert.Equal("USD", balance.Currency);

        var usage = await client.GetUsageAsync(new DateOnly(2026, 11, 1), new DateOnly(2026, 11, 4), "type");
        Assert.Equal("from=2026-11-01&to=2026-11-04&groupBy=type", server.Requests[1].Query);
        var row = Assert.Single(usage.Days);
        Assert.Equal("turnstile", row.Type);
        Assert.Null(row.Date);
        Assert.Equal(120, row.Solved);
        Assert.Equal(3, row.Failed);
        Assert.Equal(12000, row.CostMilliCents);
        Assert.Equal("0.12", row.CostUsd);

        var plans = await client.GetPublicPlansAsync();
        Assert.Equal("/v1/public/plans", server.Requests[2].Path);
        Assert.Null(server.Requests[2].Header("Authorization"));
        Assert.Equal("Bearer uno_test_example", server.Requests[0].Header("Authorization"));
        var plan = Assert.Single(plans.Plans);
        Assert.Equal("1 Day Unlimited", plan.Name);
        Assert.Equal("unlimited", plan.Kind);
        Assert.Equal("daily", plan.Period);
        Assert.Equal(15000000, plan.FinalPriceMilliCents);
        Assert.Equal(3500, plan.SolvesPerMinute);
        Assert.Equal(1500, plan.ThreadLimit);
        Assert.Null(plan.RpsLimit);
        Assert.Null(plan.DailySolveLimit);
        Assert.Equal(new[] { "turnstile" }, plan.AllowedTypes);
        Assert.Equal(new DateTimeOffset(2026, 11, 4, 12, 0, 0, TimeSpan.Zero), plans.GeneratedAt);
    }

    [Fact]
    public async Task Configuration()
    {
        var previous = Environment.GetEnvironmentVariable(SolverUnoClient.ApiKeyEnvironmentVariable);
        try
        {
            using var server = new MockServer(Fixtures.Ok(Fixtures.Balance));

            Environment.SetEnvironmentVariable(SolverUnoClient.ApiKeyEnvironmentVariable, " uno_test_from_env ");
            using (var fromEnv = new SolverUnoClient(new SolverUnoOptions { BaseUrl = new Uri(server.BaseUrl) }))
            {
                await fromEnv.GetBalanceAsync();
            }

            Assert.Equal("Bearer uno_test_from_env", server.Requests[0].Header("Authorization"));

            using (var argumentWins = NewClient(server.BaseUrl))
            {
                await argumentWins.GetBalanceAsync();
            }

            Assert.Equal("Bearer uno_test_example", server.Requests[1].Header("Authorization"));

            Environment.SetEnvironmentVariable(SolverUnoClient.ApiKeyEnvironmentVariable, null);
            Assert.Throws<ConfigurationException>(() => new SolverUnoClient(new SolverUnoOptions { BaseUrl = new Uri(server.BaseUrl) }));
            Assert.Throws<ConfigurationException>(() => new SolverUnoClient(new SolverUnoOptions { ApiKey = "   ", BaseUrl = new Uri(server.BaseUrl) }));
            Assert.Equal(2, server.Requests.Count);

            Assert.Throws<ConfigurationException>(() => NewClient("http://example.com"));
            using (var local = NewClient(server.BaseUrl + "/"))
            {
                Assert.Equal(server.BaseUrl, local.BaseUrl);
            }

            using var client = NewClient(server.BaseUrl);
            Assert.Equal("https://api.solver.uno", new SolverUnoClient(new SolverUnoOptions { ApiKey = Fixtures.Key }).BaseUrl);
            await Assert.ThrowsAsync<ConfigurationException>(() => client.SolveAsync(TurnstileRequest, new SolveOptions { Wait = 0 }));
            await Assert.ThrowsAsync<ConfigurationException>(() => client.SolveAsync(TurnstileRequest, new SolveOptions { Wait = 121 }));
            await Assert.ThrowsAsync<ConfigurationException>(
                () => client.SolveAsync(TurnstileRequest, new SolveOptions { IdempotencyKey = new string('a', 129) }));
            await Assert.ThrowsAsync<ConfigurationException>(
                () => client.SolveAsync(TurnstileRequest, new SolveOptions { IdempotencyKey = string.Empty }));
            await Assert.ThrowsAsync<ConfigurationException>(() => client.SolveAsync(TaskRequest.Raw(string.Empty)));
            await Assert.ThrowsAsync<ConfigurationException>(() => client.ReportTaskAsync("id", (Verdict)7));
            Assert.Equal(2, server.Requests.Count);

            var withKey = new SolverUnoOptions { ApiKey = Fixtures.Key, BaseUrl = new Uri(server.BaseUrl) };
            using (var shortTimeout = new HttpClient { Timeout = TimeSpan.FromSeconds(100) })
            {
                Assert.Throws<ConfigurationException>(() => new SolverUnoClient(withKey, shortTimeout));
            }

            using (var infinite = new HttpClient { Timeout = System.Threading.Timeout.InfiniteTimeSpan })
            using (var longTimeout = new HttpClient { Timeout = TimeSpan.FromSeconds(130) })
            {
                using var a = new SolverUnoClient(withKey, infinite);
                using var b = new SolverUnoClient(withKey, longTimeout);
            }

            var options = new SolverUnoOptions { ApiKey = Fixtures.Key };
            Assert.DoesNotContain(Fixtures.Key, options.ToString());
        }
        finally
        {
            Environment.SetEnvironmentVariable(SolverUnoClient.ApiKeyEnvironmentVariable, previous);
        }
    }

    [Fact]
    public async Task NonJsonError()
    {
        using var server = new MockServer(new MockResponse(502, "<html><body>Bad Gateway</body></html>", ContentType: "text/html"));
        using var client = NewClient(server.BaseUrl, maxRetries: 0);

        var error = await Assert.ThrowsAsync<ServerException>(() => client.GetBalanceAsync());

        Assert.Equal(502, error.StatusCode);
        Assert.Null(error.Code);
        Assert.Equal("<html><body>Bad Gateway</body></html>", error.Body);
        Assert.Single(server.Requests);
    }

    [Fact]
    public async Task RawRequestMatchesBuilder()
    {
        using var server = new MockServer(Fixtures.Ok(Fixtures.TaskReady));
        using var client = NewClient(server.BaseUrl);

        await client.SolveAsync(TaskRequest.Raw("turnstile", new Dictionary<string, object?>
        {
            ["websiteURL"] = "https://example.com/login",
            ["websiteKey"] = "0x4AAAAAAAXXXXXXXXXXXXXX",
            ["action"] = null,
        }));
        await client.SolveAsync(TurnstileRequest);

        Assert.Equal(server.Requests[1].Body, server.Requests[0].Body);
    }

    [Fact]
    public async Task CallerCancellationIsNotWrapped()
    {
        using var server = new MockServer(new MockResponse(200, Fixtures.TaskReady, Delay: TimeSpan.FromSeconds(2)));
        using var client = NewClient(server.BaseUrl);
        using var cancel = new CancellationTokenSource(TimeSpan.FromMilliseconds(200));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => client.SolveAsync(TurnstileRequest, cancellationToken: cancel.Token));
        Assert.Single(server.Requests);
    }

    [Fact]
    public void SolutionAccessors()
    {
        var solution = JsonSerializer.Deserialize<Solution>(
            """{"cookies":{"cf_clearance":"abc"},"userAgent":"UA","headers":{"x-kpsdk-ct":"1"},"captcha_id":"c"}""")!;

        Assert.Equal("abc", solution.Cookies!["cf_clearance"]);
        Assert.Equal("UA", solution.UserAgent);
        Assert.Equal("1", solution.Headers!["x-kpsdk-ct"]);
        Assert.Equal("c", solution.CaptchaId);
        Assert.Null(solution.Token);
    }
}
