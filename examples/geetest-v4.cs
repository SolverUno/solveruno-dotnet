// GeeTest v4: https://solver.uno/en/captcha/geetest-v4
// dotnet run --project examples -- geetest-v4
// The solution carries captcha_id, lot_number, pass_token, gen_time and captcha_output.
using SolverUno;
using SolverUno.Tasks;

internal static partial class Examples
{
    public static TaskRequest GeetestV4Task() => new GeetestV4
    {
        WebsiteUrl = "https://example.com/login",
        CaptchaId = "e392e1d7fd421dc63325744d5a2b9c73",
    };
}
