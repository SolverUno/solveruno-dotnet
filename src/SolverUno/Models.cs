using System.Text.Json;
using System.Text.Json.Serialization;

namespace SolverUno;

/// <summary>A captcha task. Named <c>SolverTask</c> so it does not clash with <see cref="System.Threading.Tasks.Task"/>.</summary>
public sealed class SolverTask
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>Captcha type slug, see <see cref="TaskTypes"/>.</summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    /// <summary><c>queued</c>, <c>solving</c>, <c>ready</c> or <c>failed</c>.</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>Present when the task is ready.</summary>
    [JsonPropertyName("solution")]
    public Solution? Solution { get; init; }

    /// <summary>Present when the task failed.</summary>
    [JsonPropertyName("error")]
    public ErrorDetail? Error { get; init; }

    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonPropertyName("finishedAt")]
    public DateTimeOffset? FinishedAt { get; init; }

    /// <summary>Charge in milli-cents (1 USD = 100000). Absent until ready, for failed tasks and for sandbox keys.</summary>
    [JsonPropertyName("costMilliCents")]
    public long? CostMilliCents { get; init; }

    /// <summary>The same charge as decimal USD text.</summary>
    [JsonPropertyName("costUsd")]
    public string? CostUsd { get; init; }
}

/// <summary>
/// The solution object. Its fields depend on the captcha type (a sandbox key returns only <c>token</c>),
/// so the raw JSON is kept and the accessors return null when a field is absent.
/// </summary>
[JsonConverter(typeof(SolutionConverter))]
public sealed class Solution
{
    public Solution(JsonElement raw)
    {
        Raw = raw.Clone();
    }

    /// <summary>The whole solution object as received.</summary>
    public JsonElement Raw { get; }

    public string? Token => GetString("token");

    /// <summary>Reuse it together with the same proxy.</summary>
    public string? UserAgent => GetString("userAgent");

    public string? Challenge => GetString("challenge");

    public string? Validate => GetString("validate");

    public string? Seccode => GetString("seccode");

    public string? CaptchaId => GetString("captcha_id");

    public string? LotNumber => GetString("lot_number");

    public string? PassToken => GetString("pass_token");

    public string? GenTime => GetString("gen_time");

    public string? CaptchaOutput => GetString("captcha_output");

    public string? Cookie => GetString("cookie");

    public IReadOnlyDictionary<string, string>? Cookies => GetStringMap("cookies");

    public IReadOnlyDictionary<string, string>? Headers => GetStringMap("headers");

    public string? Text => GetString("text");

    /// <summary>Any string field of the solution by its wire name.</summary>
    public string? GetString(string name) =>
        Raw.ValueKind == JsonValueKind.Object
        && Raw.TryGetProperty(name, out var value)
        && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    private IReadOnlyDictionary<string, string>? GetStringMap(string name)
    {
        if (Raw.ValueKind != JsonValueKind.Object
            || !Raw.TryGetProperty(name, out var value)
            || value.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        var map = new Dictionary<string, string>();
        foreach (var property in value.EnumerateObject())
        {
            if (property.Value.ValueKind == JsonValueKind.String)
            {
                map[property.Name] = property.Value.GetString()!;
            }
        }

        return map;
    }

    public override string ToString() => Raw.GetRawText();
}

internal sealed class SolutionConverter : JsonConverter<Solution>
{
    public override Solution Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        new(JsonElement.ParseValue(ref reader));

    public override void Write(Utf8JsonWriter writer, Solution value, JsonSerializerOptions options) =>
        value.Raw.WriteTo(writer);
}

/// <summary>Error object inside a failed task and inside the error envelope.</summary>
public sealed class ErrorDetail
{
    [JsonPropertyName("code")]
    public required string Code { get; init; }

    [JsonPropertyName("message")]
    public string Message { get; init; } = string.Empty;

    [JsonPropertyName("docs")]
    public string? Docs { get; init; }

    [JsonPropertyName("requestId")]
    public string? RequestId { get; init; }

    [JsonPropertyName("fields")]
    public IReadOnlyList<FieldError>? Fields { get; init; }
}

/// <summary>Verdict for <see cref="SolverUnoClient.ReportTaskAsync"/>.</summary>
public enum Verdict
{
    /// <summary>The site accepted the solution.</summary>
    Good,

    /// <summary>The site rejected the solution.</summary>
    Incorrect,
}

/// <summary>Account balance. 1 cent = 1000 milli-cents, 1 USD = 100000.</summary>
public sealed class Balance
{
    [JsonPropertyName("balanceMilliCents")]
    public required long BalanceMilliCents { get; init; }

    [JsonPropertyName("balanceUsd")]
    public required string BalanceUsd { get; init; }

    [JsonPropertyName("currency")]
    public string Currency { get; init; } = "USD";
}

/// <summary>Usage report for an inclusive UTC date range.</summary>
public sealed class Usage
{
    [JsonPropertyName("from")]
    public required string From { get; init; }

    [JsonPropertyName("to")]
    public required string To { get; init; }

    [JsonPropertyName("days")]
    public required IReadOnlyList<UsageRow> Days { get; init; }
}

/// <summary>One usage group.</summary>
public sealed class UsageRow
{
    /// <summary>Absent with <c>groupBy=type</c> or <c>key</c>.</summary>
    [JsonPropertyName("date")]
    public string? Date { get; init; }

    /// <summary>Absent with <c>groupBy=day</c> or <c>key</c>.</summary>
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>Only with <c>groupBy=key</c>.</summary>
    [JsonPropertyName("keyId")]
    public string? KeyId { get; init; }

    [JsonPropertyName("solved")]
    public int Solved { get; init; }

    [JsonPropertyName("failed")]
    public int Failed { get; init; }

    [JsonPropertyName("costMilliCents")]
    public long CostMilliCents { get; init; }

    [JsonPropertyName("costUsd")]
    public string? CostUsd { get; init; }
}

/// <summary>The public plan catalogue.</summary>
public sealed class PublicPlans
{
    [JsonPropertyName("plans")]
    public required IReadOnlyList<Plan> Plans { get; init; }

    [JsonPropertyName("generatedAt")]
    public required DateTimeOffset GeneratedAt { get; init; }
}

/// <summary>A plan. Prices in milli-cents (1 USD = 100000) and as decimal USD text.</summary>
public sealed class Plan
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary><c>payg</c>, <c>subscription</c>, <c>unlimited</c> or <c>pack</c>.</summary>
    [JsonPropertyName("kind")]
    public required string Kind { get; init; }

    /// <summary><c>hourly</c>, <c>daily</c>, <c>weekly</c>, <c>monthly</c>, <c>yearly</c>, <c>lifetime</c> or null.</summary>
    [JsonPropertyName("period")]
    public string? Period { get; init; }

    [JsonPropertyName("priceMilliCents")]
    public long PriceMilliCents { get; init; }

    [JsonPropertyName("priceUsd")]
    public string? PriceUsd { get; init; }

    [JsonPropertyName("discountPct")]
    public int DiscountPct { get; init; }

    [JsonPropertyName("finalPriceMilliCents")]
    public long FinalPriceMilliCents { get; init; }

    [JsonPropertyName("finalPriceUsd")]
    public string? FinalPriceUsd { get; init; }

    [JsonPropertyName("solvesPerMinute")]
    public int? SolvesPerMinute { get; init; }

    /// <summary>Concurrent tasks; null means no plan limit.</summary>
    [JsonPropertyName("threadLimit")]
    public int? ThreadLimit { get; init; }

    [JsonPropertyName("rpsLimit")]
    public int? RpsLimit { get; init; }

    [JsonPropertyName("dailySolveLimit")]
    public int? DailySolveLimit { get; init; }

    [JsonPropertyName("includedSolves")]
    public int IncludedSolves { get; init; }

    /// <summary>Null means every type.</summary>
    [JsonPropertyName("allowedTypes")]
    public IReadOnlyList<string>? AllowedTypes { get; init; }

    [JsonPropertyName("priority")]
    public int Priority { get; init; }
}
