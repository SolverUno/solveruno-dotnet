// reCAPTCHA Mobile (soon: TYPE_DISABLED until enabled): https://solver.uno/en/captcha/recaptcha-mobile
// dotnet run --project examples -- recaptcha-mobile
using SolverUno;
using SolverUno.Tasks;

internal static partial class Examples
{
    public static TaskRequest RecaptchaMobileTask() => new RecaptchaMobile
    {
        AppPackageName = "com.example.app",
        AppKey = "6LcXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX",
        AppAction = "login",
    };
}
