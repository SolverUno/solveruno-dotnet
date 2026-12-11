using SolverUno;

internal static partial class Examples
{
    public static readonly IReadOnlyDictionary<string, Func<TaskRequest>> All = new Dictionary<string, Func<TaskRequest>>
    {
        ["recaptcha-v2"] = RecaptchaV2Task,
        ["recaptcha-v3"] = RecaptchaV3Task,
        ["recaptcha-mobile"] = RecaptchaMobileTask,
        ["hcaptcha"] = HcaptchaTask,
        ["turnstile"] = TurnstileTask,
        ["geetest-v3"] = GeetestV3Task,
        ["geetest-v4"] = GeetestV4Task,
        ["funcaptcha"] = FuncaptchaTask,
        ["datadome"] = DatadomeTask,
        ["cloudflare-challenge"] = CloudflareChallengeTask,
        ["aws-waf"] = AwsWafTask,
        ["mtcaptcha"] = MtcaptchaTask,
        ["akamai"] = AkamaiTask,
        ["imperva"] = ImpervaTask,
        ["kasada"] = KasadaTask,
        ["image-to-text"] = ImageToTextTask,
    };

    /// <summary>Solves the request with the key from SOLVER_UNO_KEY and prints what the solution holds.</summary>
    public static async Task<int> SolveAndPrintAsync(TaskRequest request)
    {
        using var client = new SolverUnoClient();
        try
        {
            var task = await client.SolveAsync(request);
            Console.WriteLine($"task {task.Id}: {task.Status}");
            var solution = task.Solution;
            if (solution is null)
            {
                return 1;
            }

            Print("token", solution.Token);
            Print("text", solution.Text);
            Print("cookie", solution.Cookie);
            Print("userAgent", solution.UserAgent);
            Print("challenge", solution.Challenge);
            Print("validate", solution.Validate);
            Print("seccode", solution.Seccode);
            Print("captcha_id", solution.CaptchaId);
            Print("lot_number", solution.LotNumber);
            Print("pass_token", solution.PassToken);
            Print("gen_time", solution.GenTime);
            Print("captcha_output", solution.CaptchaOutput);
            foreach (var (name, value) in solution.Cookies ?? new Dictionary<string, string>())
            {
                Print("cookie " + name, value);
            }

            foreach (var (name, value) in solution.Headers ?? new Dictionary<string, string>())
            {
                Print("header " + name, value);
            }

            return 0;
        }
        catch (TaskFailedException e)
        {
            Console.Error.WriteLine($"task failed ({e.Code}), nothing was charged: {e.ErrorMessage}");
        }
        catch (PermissionDeniedException e) when (e.Code == ErrorCodes.TypeDisabled)
        {
            Console.Error.WriteLine("This captcha type is not enabled yet (TYPE_DISABLED).");
        }
        catch (ApiException e)
        {
            Console.Error.WriteLine(e.Message);
            foreach (var field in e.Fields)
            {
                Console.Error.WriteLine($"  {field.Field}: {field.Message}");
            }
        }
        catch (NetworkException e)
        {
            Console.Error.WriteLine((e.IsTimeout ? "timeout: " : "network error: ") + e.Message);
        }

        return 1;
    }

    private static void Print(string label, string? value)
    {
        if (value is not null)
        {
            Console.WriteLine($"{label}: {value}");
        }
    }
}
