// Cloudflare Turnstile: https://solver.uno/en/captcha/turnstile
// dotnet run --project examples -- turnstile
// Put the token into cf-turnstile-response.
using SolverUno;
using SolverUno.Tasks;

internal static partial class Examples
{
    public static TaskRequest TurnstileTask() => new Turnstile
    {
        WebsiteUrl = "https://example.com/login",
        WebsiteKey = "0x4AAAAAAAXXXXXXXXXXXXXX",
    };
}
