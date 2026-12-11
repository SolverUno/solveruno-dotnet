// GeeTest v3: https://solver.uno/en/captcha/geetest-v3
// dotnet run --project examples -- geetest-v3
// Challenge is single use: fetch a fresh one right before each solve. The solution carries challenge, validate and seccode.
using SolverUno;
using SolverUno.Tasks;

internal static partial class Examples
{
    public static TaskRequest GeetestV3Task() => new GeetestV3
    {
        WebsiteUrl = "https://example.com/login",
        Gt = "022397c99c9f646f6477822485f30404",
        Challenge = "a66f31a53a4ab5e4b0e5e7e5b8d1e4c2",
    };
}
