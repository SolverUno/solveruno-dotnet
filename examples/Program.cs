// Runs one example: dotnet run --project examples -- <name>
// Names: quickstart (default) or a captcha type slug such as turnstile, hcaptcha, image-to-text.
using SolverUno;

var name = args.Length > 0 ? args[0] : "quickstart";
if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(SolverUnoClient.ApiKeyEnvironmentVariable)))
{
    Console.Error.WriteLine("Set SOLVER_UNO_KEY first, for example: export SOLVER_UNO_KEY=uno_test_... (free sandbox key).");
    return 1;
}

if (name == "quickstart")
{
    return await Quickstart.RunAsync();
}

if (!Examples.All.TryGetValue(name, out var build))
{
    Console.Error.WriteLine("Unknown example '" + name + "'. Choose one of: quickstart, " + string.Join(", ", Examples.All.Keys));
    return 2;
}

return await Examples.SolveAndPrintAsync(build());
