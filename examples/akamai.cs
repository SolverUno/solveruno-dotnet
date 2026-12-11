// Akamai Bot Manager (soon: TYPE_DISABLED until enabled): https://solver.uno/en/captcha/akamai
// dotnet run --project examples -- akamai
using SolverUno;
using SolverUno.Tasks;

internal static partial class Examples
{
    public static TaskRequest AkamaiTask() => new Akamai
    {
        WebsiteUrl = "https://example.com/login",
        Proxy = "http://user:pass@203.0.113.10:8080",
        UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/130.0.0.0 Safari/537.36",
    };
}
