# solver.uno .NET SDK

Solve reCAPTCHA, hCaptcha, Turnstile, GeeTest and 12 more captcha types with one request.

[![CI](https://github.com/SolverUno/solveruno-dotnet/actions/workflows/ci.yml/badge.svg)](https://github.com/SolverUno/solveruno-dotnet/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-94DB08.svg)](LICENSE)
![.NET 8+](https://img.shields.io/badge/.NET-8.0%2B-512BD4.svg)

## What is solver.uno

[solver.uno](https://solver.uno) is a captcha solving API. One request solves one captcha: `POST /v1/solve` keeps the
connection open until the task is finished (up to 120 s), so there is no polling. You pay per solved task from a
prepaid balance; failed and timed-out tasks cost nothing, and `uno_test_` sandbox keys are free.

This library is a typed, async client built only on `HttpClient` and `System.Text.Json`: no third-party dependencies.

## Install

Requires .NET 8 or later.

```bash
git clone https://github.com/SolverUno/solveruno-dotnet
dotnet pack solveruno-dotnet/src/SolverUno -c Release -o ./nupkg
dotnet add package SolverUno --version 0.1.0 --source ./nupkg
```

A release on NuGet is planned; until then install from this repository.

## Quick start (sandbox)

```bash
export SOLVER_UNO_KEY=uno_test_...          # PowerShell: $env:SOLVER_UNO_KEY = "uno_test_..."
```

```csharp
using SolverUno;
using SolverUno.Tasks;

using var client = new SolverUnoClient(); // reads SOLVER_UNO_KEY

var task = await client.SolveAsync(new Turnstile
{
    WebsiteUrl = "https://example.com/login",
    WebsiteKey = "0x4AAAAAAAXXXXXXXXXXXXXX",
});

Console.WriteLine(task.Solution?.Token);
```

A sandbox key is validated like a live key but never reaches a solver: after about a second it returns a `ready` task
whose `token` is a placeholder starting with `uno_test_`, for every captcha type, and it costs nothing. Switch to a
`uno_live_` key to solve for real; nothing else changes.

The same program is in [`examples/quickstart.cs`](examples/quickstart.cs); every captcha type has its own file in
[`examples/`](examples), run one with `dotnet run --project examples -- turnstile`.

## Usage

### Client

```csharp
using var client = new SolverUnoClient(new SolverUnoOptions
{
    ApiKey = configuration["SOLVER_UNO_KEY"],      // default: the SOLVER_UNO_KEY environment variable
    BaseUrl = new Uri("https://api.solver.uno"),   // default
    Timeout = TimeSpan.FromSeconds(130),           // per attempt, default
    MaxRetries = 3,                                // default; 0 disables retries
});
```

The client is thread-safe and reuses connections: create one and share it. You can pass your own `HttpClient`
(for example from `IHttpClientFactory`) as the second constructor argument; the client then leaves its lifetime to you.
Its `Timeout` must be `Timeout.InfiniteTimeSpan` or at least the SDK timeout (130 s by default), otherwise the constructor throws `ConfigurationException`.
Every method is async and takes a `CancellationToken` as the last argument.

### Raw form

Every builder is a `TaskRequest`. For a type or parameter the SDK does not model yet, send the wire names directly:

```csharp
var task = await client.SolveAsync(TaskRequest.Raw("turnstile", new Dictionary<string, object?>
{
    ["websiteURL"] = "https://example.com/login",
    ["websiteKey"] = "0x4AAAAAAAXXXXXXXXXXXXXX",
}));
```

### Wait and idempotency key

```csharp
var task = await client.SolveAsync(request, new SolveOptions
{
    Wait = 60,                      // seconds the server keeps the request open, 1..120
    IdempotencyKey = "order-42",    // default: a new random UUID per call
});
```

The server remembers a key for 24 hours per account: the same key with the same body waits for the same task and is
charged once; the same key with a different body is rejected with `VALIDATION_FAILED`.

### Reading the solution

The fields depend on the captcha type, so `Solution` keeps the raw JSON and exposes nullable accessors:

```csharp
var solution = task.Solution!;
string? token = solution.Token;                         // token types
string? userAgent = solution.UserAgent;                 // reuse it with the same proxy
IReadOnlyDictionary<string, string>? cookies = solution.Cookies;   // cloudflare-challenge, akamai, imperva
string? cookie = solution.Cookie;                       // datadome, aws-waf
string? text = solution.Text;                           // image-to-text
JsonElement raw = solution.Raw;                         // everything as received
```

`task.CostMilliCents` and `task.CostUsd` carry the charge (1 USD = 100000 milli-cents; absent for sandbox keys).

### Get a task

```csharp
SolverTask task = await client.GetTaskAsync("0193a5b2-7c41-7e2a-9f3d-5b8c1e6a4d20"); // any status, failed included
```

### Report a solution

```csharp
await client.ReportTaskAsync(task.Id, Verdict.Incorrect); // or Verdict.Good; repeats keep the first verdict
```

### Balance

```csharp
Balance balance = await client.GetBalanceAsync();
Console.WriteLine($"{balance.BalanceUsd} {balance.Currency}"); // balance.BalanceMilliCents for arithmetic
```

### Usage

```csharp
Usage usage = await client.GetUsageAsync(new DateOnly(2026, 11, 1), new DateOnly(2026, 11, 30), groupBy: "type");
foreach (var row in usage.Days)
{
    Console.WriteLine($"{row.Type}: {row.Solved} solved, {row.Failed} failed, {row.CostUsd} USD");
}
```

The range is inclusive, in UTC, at most 90 days; `groupBy` is `day`, `type` or `key`.

### Public plans

```csharp
PublicPlans catalogue = await client.GetPublicPlansAsync(); // sent without the API key
foreach (var plan in catalogue.Plans)
{
    Console.WriteLine($"{plan.Name}: {plan.FinalPriceUsd} USD");
}
```

## Captcha types

Builders live in `SolverUno.Tasks`; the slugs are also in `TaskTypes`. Required properties are C# `required` members.

| Type | Builder | Required | Docs |
|---|---|---|---|
| `recaptcha-v2` | `RecaptchaV2` | `WebsiteUrl`, `WebsiteKey` | [recaptcha-v2](https://solver.uno/en/captcha/recaptcha-v2) |
| `recaptcha-v3` | `RecaptchaV3` | `WebsiteUrl`, `WebsiteKey`, `PageAction` | [recaptcha-v3](https://solver.uno/en/captcha/recaptcha-v3) |
| `recaptcha-mobile` (soon) | `RecaptchaMobile` | `AppPackageName`, `AppKey`, `AppAction` | [recaptcha-mobile](https://solver.uno/en/captcha/recaptcha-mobile) |
| `hcaptcha` | `Hcaptcha` | `WebsiteUrl`, `WebsiteKey` | [hcaptcha](https://solver.uno/en/captcha/hcaptcha) |
| `turnstile` | `Turnstile` | `WebsiteUrl`, `WebsiteKey` | [turnstile](https://solver.uno/en/captcha/turnstile) |
| `geetest-v3` | `GeetestV3` | `WebsiteUrl`, `Gt`, `Challenge` | [geetest-v3](https://solver.uno/en/captcha/geetest-v3) |
| `geetest-v4` | `GeetestV4` | `WebsiteUrl`, `CaptchaId` | [geetest-v4](https://solver.uno/en/captcha/geetest-v4) |
| `funcaptcha` | `Funcaptcha` | `WebsiteUrl`, `WebsitePublicKey` | [funcaptcha](https://solver.uno/en/captcha/funcaptcha) |
| `datadome` | `Datadome` | `WebsiteUrl`, `CaptchaUrl`, `Proxy`, `UserAgent` | [datadome](https://solver.uno/en/captcha/datadome) |
| `cloudflare-challenge` | `CloudflareChallenge` | `WebsiteUrl`, `Proxy`, `UserAgent` | [cloudflare-challenge](https://solver.uno/en/captcha/cloudflare-challenge) |
| `aws-waf` | `AwsWaf` | `WebsiteUrl`, `WebsiteKey`, `Iv`, `Context` | [aws-waf](https://solver.uno/en/captcha/aws-waf) |
| `mtcaptcha` | `Mtcaptcha` | `WebsiteUrl`, `WebsiteKey` | [mtcaptcha](https://solver.uno/en/captcha/mtcaptcha) |
| `akamai` (soon) | `Akamai` | `WebsiteUrl`, `Proxy`, `UserAgent` | [akamai](https://solver.uno/en/captcha/akamai) |
| `imperva` (soon) | `Imperva` | `WebsiteUrl`, `ScriptUrl`, `Cookies`, `Proxy` | [imperva](https://solver.uno/en/captcha/imperva) |
| `kasada` (soon) | `Kasada` | `WebsiteUrl`, `Proxy`, `UserAgent` | [kasada](https://solver.uno/en/captcha/kasada) |
| `image-to-text` | `ImageToText` | `Body` (Base64, or `ImageToText.FromBytes(bytes)`) | [image-to-text](https://solver.uno/en/captcha/image-to-text) |

Types marked "soon" are not enabled yet; until they are, the API answers `TYPE_DISABLED` (403). The builders exist so
your code is ready when they open. Every builder also has the optional properties listed on its docs page
(`Proxy`, `UserAgent`, `CallbackUrl` and the type-specific ones); `ImageToText.CaseSensitive` is sent as `case`.

Some catalogue pages are variants of the types above:

| Page | Send as |
|---|---|
| [reCAPTCHA Enterprise](https://solver.uno/en/captcha/recaptcha-enterprise) | `RecaptchaV2` or `RecaptchaV3` with `IsEnterprise = true` |
| [hCaptcha Enterprise](https://solver.uno/en/captcha/hcaptcha-enterprise) | `Hcaptcha` with `IsEnterprise = true` |
| [Cloudflare WAF](https://solver.uno/en/captcha/cloudflare-waf) | `CloudflareChallenge` with `Variant = "waf"` |
| [Cloudflare Interstitial](https://solver.uno/en/captcha/cloudflare-interstitial) | `CloudflareChallenge` with `Variant = "interstitial"` |
| [Cloudflare UAM](https://solver.uno/en/captcha/cloudflare-uam) | `CloudflareChallenge` with `Variant = "uam"` |
| [Cloudflare JS Challenge](https://solver.uno/en/captcha/cloudflare-js-challenge) | `CloudflareChallenge` with `Variant = "js"` |

## Errors

Every exception derives from `SolverUnoException`. API errors are classified by HTTP status, so a new error code
still lands in the right class; the code itself is in `Code` (constants in `ErrorCodes`).

| Exception | When | Codes |
|---|---|---|
| `ConfigurationException` | Missing key, bad base URL, bad `Wait`, bad idempotency key or verdict; nothing was sent | |
| `ApiException` | Any non-2xx answer. `StatusCode`, `Code`, `ErrorMessage`, `RequestId`, `Docs`, `Fields`, `RetryAfter`, `Body`, `IdempotencyKey` | |
| `ValidationException` | 400 | `VALIDATION_FAILED` (`Fields` says which parameter) |
| `AuthenticationException` | 401 | `KEY_INVALID`, `KEY_REVOKED`, `KEY_EXPIRED` |
| `InsufficientFundsException` | 402 | `BALANCE_INSUFFICIENT`, `BUDGET_EXCEEDED` |
| `PermissionDeniedException` | 403 | `IP_NOT_ALLOWED`, `SCOPE_MISSING`, `TYPE_DISABLED` |
| `NotFoundException` | 404 | `TASK_NOT_FOUND` |
| `RateLimitException` | 429 | `RATE_LIMITED`, `DAILY_LIMIT_REACHED` |
| `ServerException` | 5xx | `INTERNAL_ERROR`, `NO_PROVIDER`, `MAINTENANCE` |
| `TaskFailedException` | The solve finished with `status: failed` (not charged). `Task`, `Code`, `ErrorMessage`, `IdempotencyKey` | `TASK_TIMEOUT`, `NO_PROVIDER` |
| `NetworkException` | DNS, connection, TLS, reset or timeout. `IsTimeout`, `IdempotencyKey`, `InnerException` | |
| `SolverUnoException` | A 2xx body that is not the expected JSON | |

Cancelling your own `CancellationToken` throws the usual `OperationCanceledException`, not wrapped.

```csharp
try
{
    var task = await client.SolveAsync(request);
    Console.WriteLine(task.Solution?.Token);
}
catch (AuthenticationException e)
{
    Console.Error.WriteLine($"The key was rejected: {e.Code}");
}
catch (ValidationException e)
{
    foreach (var field in e.Fields)
    {
        Console.Error.WriteLine($"{field.Field}: {field.Message}");
    }
}
catch (InsufficientFundsException)
{
    Console.Error.WriteLine("Top up the balance at https://solver.uno");
}
catch (TaskFailedException e)
{
    Console.Error.WriteLine($"Not solved ({e.Code}); nothing was charged.");
}
catch (NetworkException e)
{
    Console.Error.WriteLine($"Network problem (timeout: {e.IsTimeout}); retry with key {e.IdempotencyKey}");
}
```

Messages look like `401 KEY_INVALID: The API key is not valid. (request req_...)` and never contain the key.

## Retries and timeouts

Every method retries transient failures, up to `MaxRetries` (default 3) after the first attempt:

- Retried: network errors and timeouts, 429 `RATE_LIMITED`, 500, 502, 503 (including `NO_PROVIDER` and
  `MAINTENANCE`) and 504.
- Not retried: 429 `DAILY_LIMIT_REACHED` (it lasts until midnight UTC), any other 4xx, and a failed task.
- The wait before retry *n* is the `Retry-After` header when the server sends one, otherwise 1, 2, 4, 8, then 16 seconds,
  plus random jitter of up to the same amount. A `Retry-After` above 60 seconds is not waited out: the exception is
  thrown at once and its `RetryAfter` tells you when to come back.
- Each attempt has its own timeout, 130 s by default, which covers the 120 s a solve can stay open.
- A solve sends the same `Idempotency-Key` on every retry, so a retry never creates or pays for a second task. The key
  is on every exception thrown by `SolveAsync` (`IdempotencyKey`): repeat the call later with that key to reattach to
  the same task.
- Set `MaxRetries = 0` to handle retries yourself. Your `CancellationToken` stops a call at once, also during a backoff.

## Links

- Website: https://solver.uno
- Documentation: https://solver.uno/en/docs
- API reference: https://solver.uno/en/docs/api
- OpenAPI: https://solver.uno/openapi.json
- Errors: https://solver.uno/en/docs/errors
- llms.txt: https://solver.uno/llms.txt
- llms-full.txt: https://solver.uno/llms-full.txt
- agents.md: https://solver.uno/agents.md
- Telegram: https://t.me/solveruno
- Pricing: https://solver.uno/en/pricing

## License

MIT, see [LICENSE](LICENSE).
