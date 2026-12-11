// Kasada (soon: TYPE_DISABLED until enabled): https://solver.uno/en/captcha/kasada
// dotnet run --project examples -- kasada
// The solution carries headers (x-kpsdk-ct, x-kpsdk-cd, ...) to send with the protected request.
using SolverUno;
using SolverUno.Tasks;

internal static partial class Examples
{
    public static TaskRequest KasadaTask() => new Kasada
    {
        WebsiteUrl = "https://example.com/login",
        Proxy = "http://user:pass@203.0.113.10:8080",
        UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/130.0.0.0 Safari/537.36",
    };
}
