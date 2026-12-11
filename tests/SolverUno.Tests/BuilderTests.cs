using SolverUno.Tasks;
using Xunit;

namespace SolverUno.Tests;

public sealed class BuilderTests
{
    private const string Url = "https://example.com/login";
    private const string Ua = "Mozilla/5.0";
    private const string Proxy = "http://user:pass@203.0.113.10:8080";

    public static TheoryData<TaskRequest, string> Cases => new()
    {
        { new RecaptchaV2 { WebsiteUrl = Url, WebsiteKey = "k" }, """{"type":"recaptcha-v2","websiteURL":"https://example.com/login","websiteKey":"k"}""" },
        { new RecaptchaV3 { WebsiteUrl = Url, WebsiteKey = "k", PageAction = "login" }, """{"type":"recaptcha-v3","websiteURL":"https://example.com/login","websiteKey":"k","pageAction":"login"}""" },
        { new RecaptchaMobile { AppPackageName = "com.example.app", AppKey = "k", AppAction = "login" }, """{"type":"recaptcha-mobile","appPackageName":"com.example.app","appKey":"k","appAction":"login"}""" },
        { new Hcaptcha { WebsiteUrl = Url, WebsiteKey = "k" }, """{"type":"hcaptcha","websiteURL":"https://example.com/login","websiteKey":"k"}""" },
        { new Turnstile { WebsiteUrl = Url, WebsiteKey = "k" }, """{"type":"turnstile","websiteURL":"https://example.com/login","websiteKey":"k"}""" },
        { new GeetestV3 { WebsiteUrl = Url, Gt = "g", Challenge = "c" }, """{"type":"geetest-v3","websiteURL":"https://example.com/login","gt":"g","challenge":"c"}""" },
        { new GeetestV4 { WebsiteUrl = Url, CaptchaId = "c" }, """{"type":"geetest-v4","websiteURL":"https://example.com/login","captchaId":"c"}""" },
        { new Funcaptcha { WebsiteUrl = Url, WebsitePublicKey = "p" }, """{"type":"funcaptcha","websiteURL":"https://example.com/login","websitePublicKey":"p"}""" },
        { new Datadome { WebsiteUrl = Url, CaptchaUrl = "https://example.com/c", Proxy = Proxy, UserAgent = Ua }, """{"type":"datadome","websiteURL":"https://example.com/login","captchaUrl":"https://example.com/c","proxy":"http://user:pass@203.0.113.10:8080","userAgent":"Mozilla/5.0"}""" },
        { new CloudflareChallenge { WebsiteUrl = Url, Proxy = Proxy, UserAgent = Ua }, """{"type":"cloudflare-challenge","websiteURL":"https://example.com/login","proxy":"http://user:pass@203.0.113.10:8080","userAgent":"Mozilla/5.0"}""" },
        { new AwsWaf { WebsiteUrl = Url, WebsiteKey = "k", Iv = "i", Context = "c" }, """{"type":"aws-waf","websiteURL":"https://example.com/login","websiteKey":"k","iv":"i","context":"c"}""" },
        { new Mtcaptcha { WebsiteUrl = Url, WebsiteKey = "k" }, """{"type":"mtcaptcha","websiteURL":"https://example.com/login","websiteKey":"k"}""" },
        { new Akamai { WebsiteUrl = Url, Proxy = Proxy, UserAgent = Ua }, """{"type":"akamai","websiteURL":"https://example.com/login","proxy":"http://user:pass@203.0.113.10:8080","userAgent":"Mozilla/5.0"}""" },
        { new Imperva { WebsiteUrl = Url, ScriptUrl = "https://example.com/s", Cookies = "a=1", Proxy = Proxy }, """{"type":"imperva","websiteURL":"https://example.com/login","scriptUrl":"https://example.com/s","cookies":"a=1","proxy":"http://user:pass@203.0.113.10:8080"}""" },
        { new Kasada { WebsiteUrl = Url, Proxy = Proxy, UserAgent = Ua }, """{"type":"kasada","websiteURL":"https://example.com/login","proxy":"http://user:pass@203.0.113.10:8080","userAgent":"Mozilla/5.0"}""" },
        { new ImageToText { Body = "iVBORw0KGgo+/=" }, """{"type":"image-to-text","body":"iVBORw0KGgo+/="}""" },
    };

    [Theory]
    [MemberData(nameof(Cases))]
    public void Builders(TaskRequest request, string expected)
    {
        Assert.Equal(expected, SolverUnoClient.SerializeTask(request));
        Assert.Contains(request.Type, TaskTypes.All);
    }

    [Fact]
    public void CoversEveryType()
    {
        var types = Cases.Select(row => ((TaskRequest)row[0]).Type).ToList();
        Assert.Equal(TaskTypes.All, types);
        Assert.Equal(16, TaskTypes.All.Count);
    }

    [Fact]
    public void TrickyWireNames()
    {
        Assert.Equal(
            """{"type":"recaptcha-v2","websiteURL":"https://example.com/login","websiteKey":"k","isInvisible":true,"isEnterprise":true,"enterprisePayload":{"s":"v"},"dataS":"d"}""",
            SolverUnoClient.SerializeTask(new RecaptchaV2
            {
                WebsiteUrl = Url,
                WebsiteKey = "k",
                IsInvisible = true,
                IsEnterprise = true,
                EnterprisePayload = new Dictionary<string, object?> { ["s"] = "v" },
                DataS = "d",
            }));
        Assert.Equal(
            """{"type":"funcaptcha","websiteURL":"https://example.com/login","websitePublicKey":"p","funcaptchaApiJSSubdomain":"sub.example.com"}""",
            SolverUnoClient.SerializeTask(new Funcaptcha { WebsiteUrl = Url, WebsitePublicKey = "p", FuncaptchaApiJsSubdomain = "sub.example.com" }));
        Assert.Equal(
            """{"type":"image-to-text","body":"AQID","case":true,"minLength":4,"maxLength":6}""",
            SolverUnoClient.SerializeTask(ImageToText.FromBytes(new byte[] { 1, 2, 3 }) with { CaseSensitive = true, MinLength = 4, MaxLength = 6 }));
        Assert.Equal(
            """{"type":"recaptcha-v3","websiteURL":"https://example.com/login","websiteKey":"k","pageAction":"login","minScore":0.7}""",
            SolverUnoClient.SerializeTask(new RecaptchaV3 { WebsiteUrl = Url, WebsiteKey = "k", PageAction = "login", MinScore = 0.7 }));
        Assert.Equal(
            """{"type":"geetest-v3","websiteURL":"https://example.com/login","gt":"g","challenge":"c","geetestApiServerSubdomain":"api.example.com"}""",
            SolverUnoClient.SerializeTask(new GeetestV3 { WebsiteUrl = Url, Gt = "g", Challenge = "c", GeetestApiServerSubdomain = "api.example.com" }));
        Assert.Equal(
            """{"type":"imperva","websiteURL":"https://example.com/login","scriptUrl":"s","cookies":"c","proxy":"p","reese84Endpoint":"r"}""",
            SolverUnoClient.SerializeTask(new Imperva { WebsiteUrl = Url, ScriptUrl = "s", Cookies = "c", Proxy = "p", Reese84Endpoint = "r" }));
    }
}
