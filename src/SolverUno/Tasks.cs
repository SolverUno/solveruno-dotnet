// Builders for the 16 captcha types. Wire names are written out explicitly; never derive them.
namespace SolverUno.Tasks;

/// <summary><c>recaptcha-v2</c>: https://solver.uno/en/captcha/recaptcha-v2</summary>
public sealed record RecaptchaV2 : TaskRequest
{
    public override string Type => TaskTypes.RecaptchaV2;

    /// <summary>Wire name <c>websiteURL</c>. Required.</summary>
    public required string WebsiteUrl { get; init; }

    /// <summary>Wire name <c>websiteKey</c>. Required.</summary>
    public required string WebsiteKey { get; init; }

    /// <summary>Wire name <c>isInvisible</c>.</summary>
    public bool? IsInvisible { get; init; }

    /// <summary>Wire name <c>isEnterprise</c>.</summary>
    public bool? IsEnterprise { get; init; }

    /// <summary>Wire name <c>enterprisePayload</c>.</summary>
    public IReadOnlyDictionary<string, object?>? EnterprisePayload { get; init; }

    /// <summary>Wire name <c>dataS</c>.</summary>
    public string? DataS { get; init; }

    /// <summary>Wire name <c>apiDomain</c>.</summary>
    public string? ApiDomain { get; init; }

    /// <summary>Wire name <c>cookies</c>.</summary>
    public string? Cookies { get; init; }

    /// <summary>Wire name <c>proxy</c>.</summary>
    public string? Proxy { get; init; }

    /// <summary>Wire name <c>userAgent</c>.</summary>
    public string? UserAgent { get; init; }

    /// <summary>Wire name <c>callbackUrl</c>.</summary>
    public string? CallbackUrl { get; init; }

    public override IReadOnlyDictionary<string, object?> ToParams() => Params(
        ("websiteURL", WebsiteUrl),
        ("websiteKey", WebsiteKey),
        ("isInvisible", IsInvisible),
        ("isEnterprise", IsEnterprise),
        ("enterprisePayload", EnterprisePayload),
        ("dataS", DataS),
        ("apiDomain", ApiDomain),
        ("cookies", Cookies),
        ("proxy", Proxy),
        ("userAgent", UserAgent),
        ("callbackUrl", CallbackUrl));
}

/// <summary><c>recaptcha-v3</c>: https://solver.uno/en/captcha/recaptcha-v3</summary>
public sealed record RecaptchaV3 : TaskRequest
{
    public override string Type => TaskTypes.RecaptchaV3;

    /// <summary>Wire name <c>websiteURL</c>. Required.</summary>
    public required string WebsiteUrl { get; init; }

    /// <summary>Wire name <c>websiteKey</c>. Required.</summary>
    public required string WebsiteKey { get; init; }

    /// <summary>Wire name <c>pageAction</c>. Required.</summary>
    public required string PageAction { get; init; }

    /// <summary>Wire name <c>minScore</c>.</summary>
    public double? MinScore { get; init; }

    /// <summary>Wire name <c>isEnterprise</c>.</summary>
    public bool? IsEnterprise { get; init; }

    /// <summary>Wire name <c>apiDomain</c>.</summary>
    public string? ApiDomain { get; init; }

    /// <summary>Wire name <c>cookies</c>.</summary>
    public string? Cookies { get; init; }

    /// <summary>Wire name <c>proxy</c>.</summary>
    public string? Proxy { get; init; }

    /// <summary>Wire name <c>userAgent</c>.</summary>
    public string? UserAgent { get; init; }

    /// <summary>Wire name <c>callbackUrl</c>.</summary>
    public string? CallbackUrl { get; init; }

    public override IReadOnlyDictionary<string, object?> ToParams() => Params(
        ("websiteURL", WebsiteUrl),
        ("websiteKey", WebsiteKey),
        ("pageAction", PageAction),
        ("minScore", MinScore),
        ("isEnterprise", IsEnterprise),
        ("apiDomain", ApiDomain),
        ("cookies", Cookies),
        ("proxy", Proxy),
        ("userAgent", UserAgent),
        ("callbackUrl", CallbackUrl));
}

/// <summary><c>recaptcha-mobile</c>: https://solver.uno/en/captcha/recaptcha-mobile</summary>
public sealed record RecaptchaMobile : TaskRequest
{
    public override string Type => TaskTypes.RecaptchaMobile;

    /// <summary>Wire name <c>appPackageName</c>. Required.</summary>
    public required string AppPackageName { get; init; }

    /// <summary>Wire name <c>appKey</c>. Required.</summary>
    public required string AppKey { get; init; }

    /// <summary>Wire name <c>appAction</c>. Required.</summary>
    public required string AppAction { get; init; }

    /// <summary>Wire name <c>appDevice</c>.</summary>
    public string? AppDevice { get; init; }

    /// <summary>Wire name <c>proxy</c>.</summary>
    public string? Proxy { get; init; }

    /// <summary>Wire name <c>callbackUrl</c>.</summary>
    public string? CallbackUrl { get; init; }

    public override IReadOnlyDictionary<string, object?> ToParams() => Params(
        ("appPackageName", AppPackageName),
        ("appKey", AppKey),
        ("appAction", AppAction),
        ("appDevice", AppDevice),
        ("proxy", Proxy),
        ("callbackUrl", CallbackUrl));
}

/// <summary><c>hcaptcha</c>: https://solver.uno/en/captcha/hcaptcha</summary>
public sealed record Hcaptcha : TaskRequest
{
    public override string Type => TaskTypes.Hcaptcha;

    /// <summary>Wire name <c>websiteURL</c>. Required.</summary>
    public required string WebsiteUrl { get; init; }

    /// <summary>Wire name <c>websiteKey</c>. Required.</summary>
    public required string WebsiteKey { get; init; }

    /// <summary>Wire name <c>isInvisible</c>.</summary>
    public bool? IsInvisible { get; init; }

    /// <summary>Wire name <c>isEnterprise</c>.</summary>
    public bool? IsEnterprise { get; init; }

    /// <summary>Wire name <c>enterprisePayload</c>.</summary>
    public IReadOnlyDictionary<string, object?>? EnterprisePayload { get; init; }

    /// <summary>Wire name <c>proxy</c>.</summary>
    public string? Proxy { get; init; }

    /// <summary>Wire name <c>userAgent</c>.</summary>
    public string? UserAgent { get; init; }

    /// <summary>Wire name <c>callbackUrl</c>.</summary>
    public string? CallbackUrl { get; init; }

    public override IReadOnlyDictionary<string, object?> ToParams() => Params(
        ("websiteURL", WebsiteUrl),
        ("websiteKey", WebsiteKey),
        ("isInvisible", IsInvisible),
        ("isEnterprise", IsEnterprise),
        ("enterprisePayload", EnterprisePayload),
        ("proxy", Proxy),
        ("userAgent", UserAgent),
        ("callbackUrl", CallbackUrl));
}

/// <summary><c>turnstile</c>: https://solver.uno/en/captcha/turnstile</summary>
public sealed record Turnstile : TaskRequest
{
    public override string Type => TaskTypes.Turnstile;

    /// <summary>Wire name <c>websiteURL</c>. Required.</summary>
    public required string WebsiteUrl { get; init; }

    /// <summary>Wire name <c>websiteKey</c>. Required.</summary>
    public required string WebsiteKey { get; init; }

    /// <summary>Wire name <c>action</c>.</summary>
    public string? Action { get; init; }

    /// <summary>Wire name <c>data</c>.</summary>
    public string? Data { get; init; }

    /// <summary>Wire name <c>pageData</c>.</summary>
    public string? PageData { get; init; }

    /// <summary>Wire name <c>proxy</c>.</summary>
    public string? Proxy { get; init; }

    /// <summary>Wire name <c>userAgent</c>.</summary>
    public string? UserAgent { get; init; }

    /// <summary>Wire name <c>callbackUrl</c>.</summary>
    public string? CallbackUrl { get; init; }

    public override IReadOnlyDictionary<string, object?> ToParams() => Params(
        ("websiteURL", WebsiteUrl),
        ("websiteKey", WebsiteKey),
        ("action", Action),
        ("data", Data),
        ("pageData", PageData),
        ("proxy", Proxy),
        ("userAgent", UserAgent),
        ("callbackUrl", CallbackUrl));
}

/// <summary><c>geetest-v3</c>: https://solver.uno/en/captcha/geetest-v3</summary>
public sealed record GeetestV3 : TaskRequest
{
    public override string Type => TaskTypes.GeetestV3;

    /// <summary>Wire name <c>websiteURL</c>. Required.</summary>
    public required string WebsiteUrl { get; init; }

    /// <summary>Wire name <c>gt</c>. Required.</summary>
    public required string Gt { get; init; }

    /// <summary>Wire name <c>challenge</c>. Required.</summary>
    public required string Challenge { get; init; }

    /// <summary>Wire name <c>geetestApiServerSubdomain</c>.</summary>
    public string? GeetestApiServerSubdomain { get; init; }

    /// <summary>Wire name <c>proxy</c>.</summary>
    public string? Proxy { get; init; }

    /// <summary>Wire name <c>userAgent</c>.</summary>
    public string? UserAgent { get; init; }

    /// <summary>Wire name <c>callbackUrl</c>.</summary>
    public string? CallbackUrl { get; init; }

    public override IReadOnlyDictionary<string, object?> ToParams() => Params(
        ("websiteURL", WebsiteUrl),
        ("gt", Gt),
        ("challenge", Challenge),
        ("geetestApiServerSubdomain", GeetestApiServerSubdomain),
        ("proxy", Proxy),
        ("userAgent", UserAgent),
        ("callbackUrl", CallbackUrl));
}

/// <summary><c>geetest-v4</c>: https://solver.uno/en/captcha/geetest-v4</summary>
public sealed record GeetestV4 : TaskRequest
{
    public override string Type => TaskTypes.GeetestV4;

    /// <summary>Wire name <c>websiteURL</c>. Required.</summary>
    public required string WebsiteUrl { get; init; }

    /// <summary>Wire name <c>captchaId</c>. Required.</summary>
    public required string CaptchaId { get; init; }

    /// <summary>Wire name <c>proxy</c>.</summary>
    public string? Proxy { get; init; }

    /// <summary>Wire name <c>userAgent</c>.</summary>
    public string? UserAgent { get; init; }

    /// <summary>Wire name <c>callbackUrl</c>.</summary>
    public string? CallbackUrl { get; init; }

    public override IReadOnlyDictionary<string, object?> ToParams() => Params(
        ("websiteURL", WebsiteUrl),
        ("captchaId", CaptchaId),
        ("proxy", Proxy),
        ("userAgent", UserAgent),
        ("callbackUrl", CallbackUrl));
}

/// <summary><c>funcaptcha</c>: https://solver.uno/en/captcha/funcaptcha</summary>
public sealed record Funcaptcha : TaskRequest
{
    public override string Type => TaskTypes.Funcaptcha;

    /// <summary>Wire name <c>websiteURL</c>. Required.</summary>
    public required string WebsiteUrl { get; init; }

    /// <summary>Wire name <c>websitePublicKey</c>. Required.</summary>
    public required string WebsitePublicKey { get; init; }

    /// <summary>Wire name <c>funcaptchaApiJSSubdomain</c>.</summary>
    public string? FuncaptchaApiJsSubdomain { get; init; }

    /// <summary>Wire name <c>data</c>.</summary>
    public string? Data { get; init; }

    /// <summary>Wire name <c>proxy</c>.</summary>
    public string? Proxy { get; init; }

    /// <summary>Wire name <c>userAgent</c>.</summary>
    public string? UserAgent { get; init; }

    /// <summary>Wire name <c>callbackUrl</c>.</summary>
    public string? CallbackUrl { get; init; }

    public override IReadOnlyDictionary<string, object?> ToParams() => Params(
        ("websiteURL", WebsiteUrl),
        ("websitePublicKey", WebsitePublicKey),
        ("funcaptchaApiJSSubdomain", FuncaptchaApiJsSubdomain),
        ("data", Data),
        ("proxy", Proxy),
        ("userAgent", UserAgent),
        ("callbackUrl", CallbackUrl));
}

/// <summary><c>datadome</c>: https://solver.uno/en/captcha/datadome</summary>
public sealed record Datadome : TaskRequest
{
    public override string Type => TaskTypes.Datadome;

    /// <summary>Wire name <c>websiteURL</c>. Required.</summary>
    public required string WebsiteUrl { get; init; }

    /// <summary>Wire name <c>captchaUrl</c>. Required.</summary>
    public required string CaptchaUrl { get; init; }

    /// <summary>Wire name <c>proxy</c>. Required.</summary>
    public required string Proxy { get; init; }

    /// <summary>Wire name <c>userAgent</c>. Required.</summary>
    public required string UserAgent { get; init; }

    /// <summary>Wire name <c>callbackUrl</c>.</summary>
    public string? CallbackUrl { get; init; }

    public override IReadOnlyDictionary<string, object?> ToParams() => Params(
        ("websiteURL", WebsiteUrl),
        ("captchaUrl", CaptchaUrl),
        ("proxy", Proxy),
        ("userAgent", UserAgent),
        ("callbackUrl", CallbackUrl));
}

/// <summary><c>cloudflare-challenge</c>: https://solver.uno/en/captcha/cloudflare-challenge</summary>
public sealed record CloudflareChallenge : TaskRequest
{
    public override string Type => TaskTypes.CloudflareChallenge;

    /// <summary>Wire name <c>websiteURL</c>. Required.</summary>
    public required string WebsiteUrl { get; init; }

    /// <summary>Wire name <c>proxy</c>. Required.</summary>
    public required string Proxy { get; init; }

    /// <summary>Wire name <c>userAgent</c>. Required.</summary>
    public required string UserAgent { get; init; }

    /// <summary>Wire name <c>variant</c>.</summary>
    public string? Variant { get; init; }

    /// <summary>Wire name <c>html</c>.</summary>
    public string? Html { get; init; }

    /// <summary>Wire name <c>mode</c>.</summary>
    public string? Mode { get; init; }

    /// <summary>Wire name <c>websiteKey</c>.</summary>
    public string? WebsiteKey { get; init; }

    /// <summary>Wire name <c>pageAction</c>.</summary>
    public string? PageAction { get; init; }

    /// <summary>Wire name <c>data</c>.</summary>
    public string? Data { get; init; }

    /// <summary>Wire name <c>pageData</c>.</summary>
    public string? PageData { get; init; }

    /// <summary>Wire name <c>callbackUrl</c>.</summary>
    public string? CallbackUrl { get; init; }

    public override IReadOnlyDictionary<string, object?> ToParams() => Params(
        ("websiteURL", WebsiteUrl),
        ("proxy", Proxy),
        ("userAgent", UserAgent),
        ("variant", Variant),
        ("html", Html),
        ("mode", Mode),
        ("websiteKey", WebsiteKey),
        ("pageAction", PageAction),
        ("data", Data),
        ("pageData", PageData),
        ("callbackUrl", CallbackUrl));
}

/// <summary><c>aws-waf</c>: https://solver.uno/en/captcha/aws-waf</summary>
public sealed record AwsWaf : TaskRequest
{
    public override string Type => TaskTypes.AwsWaf;

    /// <summary>Wire name <c>websiteURL</c>. Required.</summary>
    public required string WebsiteUrl { get; init; }

    /// <summary>Wire name <c>websiteKey</c>. Required.</summary>
    public required string WebsiteKey { get; init; }

    /// <summary>Wire name <c>iv</c>. Required.</summary>
    public required string Iv { get; init; }

    /// <summary>Wire name <c>context</c>. Required.</summary>
    public required string Context { get; init; }

    /// <summary>Wire name <c>challengeScript</c>.</summary>
    public string? ChallengeScript { get; init; }

    /// <summary>Wire name <c>captchaScript</c>.</summary>
    public string? CaptchaScript { get; init; }

    /// <summary>Wire name <c>proxy</c>.</summary>
    public string? Proxy { get; init; }

    /// <summary>Wire name <c>callbackUrl</c>.</summary>
    public string? CallbackUrl { get; init; }

    public override IReadOnlyDictionary<string, object?> ToParams() => Params(
        ("websiteURL", WebsiteUrl),
        ("websiteKey", WebsiteKey),
        ("iv", Iv),
        ("context", Context),
        ("challengeScript", ChallengeScript),
        ("captchaScript", CaptchaScript),
        ("proxy", Proxy),
        ("callbackUrl", CallbackUrl));
}

/// <summary><c>mtcaptcha</c>: https://solver.uno/en/captcha/mtcaptcha</summary>
public sealed record Mtcaptcha : TaskRequest
{
    public override string Type => TaskTypes.Mtcaptcha;

    /// <summary>Wire name <c>websiteURL</c>. Required.</summary>
    public required string WebsiteUrl { get; init; }

    /// <summary>Wire name <c>websiteKey</c>. Required.</summary>
    public required string WebsiteKey { get; init; }

    /// <summary>Wire name <c>proxy</c>.</summary>
    public string? Proxy { get; init; }

    /// <summary>Wire name <c>userAgent</c>.</summary>
    public string? UserAgent { get; init; }

    /// <summary>Wire name <c>callbackUrl</c>.</summary>
    public string? CallbackUrl { get; init; }

    public override IReadOnlyDictionary<string, object?> ToParams() => Params(
        ("websiteURL", WebsiteUrl),
        ("websiteKey", WebsiteKey),
        ("proxy", Proxy),
        ("userAgent", UserAgent),
        ("callbackUrl", CallbackUrl));
}

/// <summary><c>akamai</c>: https://solver.uno/en/captcha/akamai</summary>
public sealed record Akamai : TaskRequest
{
    public override string Type => TaskTypes.Akamai;

    /// <summary>Wire name <c>websiteURL</c>. Required.</summary>
    public required string WebsiteUrl { get; init; }

    /// <summary>Wire name <c>proxy</c>. Required.</summary>
    public required string Proxy { get; init; }

    /// <summary>Wire name <c>userAgent</c>. Required.</summary>
    public required string UserAgent { get; init; }

    /// <summary>Wire name <c>scriptUrl</c>.</summary>
    public string? ScriptUrl { get; init; }

    /// <summary>Wire name <c>cookies</c>.</summary>
    public string? Cookies { get; init; }

    /// <summary>Wire name <c>version</c>.</summary>
    public string? Version { get; init; }

    /// <summary>Wire name <c>acceptLanguage</c>.</summary>
    public string? AcceptLanguage { get; init; }

    /// <summary>Wire name <c>callbackUrl</c>.</summary>
    public string? CallbackUrl { get; init; }

    public override IReadOnlyDictionary<string, object?> ToParams() => Params(
        ("websiteURL", WebsiteUrl),
        ("proxy", Proxy),
        ("userAgent", UserAgent),
        ("scriptUrl", ScriptUrl),
        ("cookies", Cookies),
        ("version", Version),
        ("acceptLanguage", AcceptLanguage),
        ("callbackUrl", CallbackUrl));
}

/// <summary><c>imperva</c>: https://solver.uno/en/captcha/imperva</summary>
public sealed record Imperva : TaskRequest
{
    public override string Type => TaskTypes.Imperva;

    /// <summary>Wire name <c>websiteURL</c>. Required.</summary>
    public required string WebsiteUrl { get; init; }

    /// <summary>Wire name <c>scriptUrl</c>. Required.</summary>
    public required string ScriptUrl { get; init; }

    /// <summary>Wire name <c>cookies</c>. Required.</summary>
    public required string Cookies { get; init; }

    /// <summary>Wire name <c>proxy</c>. Required.</summary>
    public required string Proxy { get; init; }

    /// <summary>Wire name <c>reese84Endpoint</c>.</summary>
    public string? Reese84Endpoint { get; init; }

    /// <summary>Wire name <c>userAgent</c>.</summary>
    public string? UserAgent { get; init; }

    /// <summary>Wire name <c>callbackUrl</c>.</summary>
    public string? CallbackUrl { get; init; }

    public override IReadOnlyDictionary<string, object?> ToParams() => Params(
        ("websiteURL", WebsiteUrl),
        ("scriptUrl", ScriptUrl),
        ("cookies", Cookies),
        ("proxy", Proxy),
        ("reese84Endpoint", Reese84Endpoint),
        ("userAgent", UserAgent),
        ("callbackUrl", CallbackUrl));
}

/// <summary><c>kasada</c>: https://solver.uno/en/captcha/kasada</summary>
public sealed record Kasada : TaskRequest
{
    public override string Type => TaskTypes.Kasada;

    /// <summary>Wire name <c>websiteURL</c>. Required.</summary>
    public required string WebsiteUrl { get; init; }

    /// <summary>Wire name <c>proxy</c>. Required.</summary>
    public required string Proxy { get; init; }

    /// <summary>Wire name <c>userAgent</c>. Required.</summary>
    public required string UserAgent { get; init; }

    /// <summary>Wire name <c>scriptUrl</c>.</summary>
    public string? ScriptUrl { get; init; }

    /// <summary>Wire name <c>callbackUrl</c>.</summary>
    public string? CallbackUrl { get; init; }

    public override IReadOnlyDictionary<string, object?> ToParams() => Params(
        ("websiteURL", WebsiteUrl),
        ("proxy", Proxy),
        ("userAgent", UserAgent),
        ("scriptUrl", ScriptUrl),
        ("callbackUrl", CallbackUrl));
}

/// <summary><c>image-to-text</c>: https://solver.uno/en/captcha/image-to-text</summary>
public sealed record ImageToText : TaskRequest
{
    public override string Type => TaskTypes.ImageToText;

    /// <summary>Wire name <c>body</c>. Required.</summary>
    public required string Body { get; init; }

    /// <summary>Wire name <c>case</c>.</summary>
    public bool? CaseSensitive { get; init; }

    /// <summary>Wire name <c>minLength</c>.</summary>
    public int? MinLength { get; init; }

    /// <summary>Wire name <c>maxLength</c>.</summary>
    public int? MaxLength { get; init; }

    /// <summary>Wire name <c>comment</c>.</summary>
    public string? Comment { get; init; }

    /// <summary>Wire name <c>callbackUrl</c>.</summary>
    public string? CallbackUrl { get; init; }

    /// <summary>Base64-encodes raw PNG, JPEG or GIF bytes into <see cref="Body"/>.</summary>
    public static ImageToText FromBytes(ReadOnlySpan<byte> image) => new() { Body = Convert.ToBase64String(image) };

    public override IReadOnlyDictionary<string, object?> ToParams() => Params(
        ("body", Body),
        ("case", CaseSensitive),
        ("minLength", MinLength),
        ("maxLength", MaxLength),
        ("comment", Comment),
        ("callbackUrl", CallbackUrl));
}
