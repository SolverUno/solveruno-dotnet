namespace SolverUno;

/// <summary>The captcha type slugs accepted by <c>POST /v1/solve</c>.</summary>
public static class TaskTypes
{
    public const string RecaptchaV2 = "recaptcha-v2";
    public const string RecaptchaV3 = "recaptcha-v3";
    public const string RecaptchaMobile = "recaptcha-mobile";
    public const string Hcaptcha = "hcaptcha";
    public const string Turnstile = "turnstile";
    public const string GeetestV3 = "geetest-v3";
    public const string GeetestV4 = "geetest-v4";
    public const string Funcaptcha = "funcaptcha";
    public const string Datadome = "datadome";
    public const string CloudflareChallenge = "cloudflare-challenge";
    public const string AwsWaf = "aws-waf";
    public const string Mtcaptcha = "mtcaptcha";
    public const string Akamai = "akamai";
    public const string Imperva = "imperva";
    public const string Kasada = "kasada";
    public const string ImageToText = "image-to-text";

    /// <summary>All 16 types, in catalogue order.</summary>
    public static IReadOnlyList<string> All { get; } = new[]
    {
        RecaptchaV2, RecaptchaV3, RecaptchaMobile, Hcaptcha, Turnstile, GeetestV3, GeetestV4, Funcaptcha,
        Datadome, CloudflareChallenge, AwsWaf, Mtcaptcha, Akamai, Imperva, Kasada, ImageToText,
    };
}

/// <summary>Stable error codes of the API. New codes may appear; <c>Code</c> properties stay plain strings.</summary>
public static class ErrorCodes
{
    public const string KeyInvalid = "KEY_INVALID";
    public const string KeyRevoked = "KEY_REVOKED";
    public const string KeyExpired = "KEY_EXPIRED";
    public const string IpNotAllowed = "IP_NOT_ALLOWED";
    public const string ScopeMissing = "SCOPE_MISSING";
    public const string RateLimited = "RATE_LIMITED";
    public const string DailyLimitReached = "DAILY_LIMIT_REACHED";
    public const string BudgetExceeded = "BUDGET_EXCEEDED";
    public const string BalanceInsufficient = "BALANCE_INSUFFICIENT";
    public const string TypeDisabled = "TYPE_DISABLED";
    public const string NoProvider = "NO_PROVIDER";
    public const string ValidationFailed = "VALIDATION_FAILED";
    public const string TaskNotFound = "TASK_NOT_FOUND";
    public const string TaskTimeout = "TASK_TIMEOUT";
    public const string Maintenance = "MAINTENANCE";
    public const string InternalError = "INTERNAL_ERROR";
}
