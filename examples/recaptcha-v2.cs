// reCAPTCHA v2: https://solver.uno/en/captcha/recaptcha-v2
// dotnet run --project examples -- recaptcha-v2
// Put the token into g-recaptcha-response and submit the form.
using SolverUno;
using SolverUno.Tasks;

internal static partial class Examples
{
    public static TaskRequest RecaptchaV2Task() => new RecaptchaV2
    {
        WebsiteUrl = "https://example.com/login",
        WebsiteKey = "6LcXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX",
    };
}
