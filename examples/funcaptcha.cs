// FunCaptcha (Arkose Labs): https://solver.uno/en/captcha/funcaptcha
// dotnet run --project examples -- funcaptcha
using SolverUno;
using SolverUno.Tasks;

internal static partial class Examples
{
    public static TaskRequest FuncaptchaTask() => new Funcaptcha
    {
        WebsiteUrl = "https://example.com/login",
        WebsitePublicKey = "00000000-0000-0000-0000-000000000000",
    };
}
