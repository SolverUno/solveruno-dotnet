// reCAPTCHA v3: https://solver.uno/en/captcha/recaptcha-v3
// dotnet run --project examples -- recaptcha-v3
// PageAction must match the action the site passes to grecaptcha.execute.
using SolverUno;
using SolverUno.Tasks;

internal static partial class Examples
{
    public static TaskRequest RecaptchaV3Task() => new RecaptchaV3
    {
        WebsiteUrl = "https://example.com/login",
        WebsiteKey = "6LcXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX",
        PageAction = "login",
    };
}
