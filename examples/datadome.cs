// DataDome: https://solver.uno/en/captcha/datadome
// dotnet run --project examples -- datadome
// Send the datadome cookie from the solution with the same proxy and user agent.
using SolverUno;
using SolverUno.Tasks;

internal static partial class Examples
{
    public static TaskRequest DatadomeTask() => new Datadome
    {
        WebsiteUrl = "https://example.com/login",
        CaptchaUrl = "https://geo.captcha-delivery.com/captcha/?initialCid=xxxxxxxx",
        Proxy = "http://user:pass@203.0.113.10:8080",
        UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/130.0.0.0 Safari/537.36",
    };
}
