// hCaptcha: https://solver.uno/en/captcha/hcaptcha
// dotnet run --project examples -- hcaptcha
// Put the token into h-captcha-response.
using SolverUno;
using SolverUno.Tasks;

internal static partial class Examples
{
    public static TaskRequest HcaptchaTask() => new Hcaptcha
    {
        WebsiteUrl = "https://example.com/login",
        WebsiteKey = "00000000-0000-0000-0000-000000000000",
    };
}
