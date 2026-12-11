// AWS WAF: https://solver.uno/en/captcha/aws-waf
// dotnet run --project examples -- aws-waf
// Send the aws-waf-token cookie from the solution.
using SolverUno;
using SolverUno.Tasks;

internal static partial class Examples
{
    public static TaskRequest AwsWafTask() => new AwsWaf
    {
        WebsiteUrl = "https://example.com/login",
        WebsiteKey = "AQIDAHjcYuXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX",
        Iv = "CgAFRjIwXXXXXXXX",
        Context = "zPT0jOl1XXXXXXXXXXXXXXXXXXXXXXXX",
    };
}
