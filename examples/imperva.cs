// Imperva / Incapsula (soon: TYPE_DISABLED until enabled): https://solver.uno/en/captcha/imperva
// dotnet run --project examples -- imperva
using SolverUno;
using SolverUno.Tasks;

internal static partial class Examples
{
    public static TaskRequest ImpervaTask() => new Imperva
    {
        WebsiteUrl = "https://example.com/login",
        ScriptUrl = "https://example.com/_Incapsula_Resource?SWJIYLWA=XXXXXXXXXXXXXXXX",
        Cookies = "visid_incap_XXXXXXX=XXXXXXXX; incap_ses_XXX_XXXXXXX=XXXXXXXX",
        Proxy = "http://user:pass@203.0.113.10:8080",
    };
}
