// MTCaptcha: https://solver.uno/en/captcha/mtcaptcha
// dotnet run --project examples -- mtcaptcha
using SolverUno;
using SolverUno.Tasks;

internal static partial class Examples
{
    public static TaskRequest MtcaptchaTask() => new Mtcaptcha
    {
        WebsiteUrl = "https://example.com/login",
        WebsiteKey = "MTPublic-XXXXXXXXX",
    };
}
