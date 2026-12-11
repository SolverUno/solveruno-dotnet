// Quick start: a sandbox Turnstile solve that prints the token.
// export SOLVER_UNO_KEY=uno_test_...   then   dotnet run --project examples
using SolverUno;
using SolverUno.Tasks;

internal static class Quickstart
{
    public static async Task<int> RunAsync()
    {
        using var client = new SolverUnoClient(); // reads SOLVER_UNO_KEY

        var task = await client.SolveAsync(new Turnstile
        {
            WebsiteUrl = "https://example.com/login",
            WebsiteKey = "0x4AAAAAAAXXXXXXXXXXXXXX",
        });

        Console.WriteLine(task.Solution?.Token);
        return 0;
    }
}
