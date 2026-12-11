// Cloudflare Challenge: https://solver.uno/en/captcha/cloudflare-challenge
// dotnet run --project examples -- cloudflare-challenge
// The solution carries cookies (cf_clearance) and the userAgent to reuse with the same proxy.
using SolverUno;
using SolverUno.Tasks;

internal static partial class Examples
{
    public static TaskRequest CloudflareChallengeTask() => new CloudflareChallenge
    {
        WebsiteUrl = "https://example.com/login",
        Proxy = "http://user:pass@203.0.113.10:8080",
        UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/130.0.0.0 Safari/537.36",
    };
}
