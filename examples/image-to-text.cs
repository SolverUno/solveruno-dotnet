// Image to text: https://solver.uno/en/captcha/image-to-text
// dotnet run --project examples -- image-to-text [path/to/captcha.png]
// Without a path a 1x1 PNG is sent; the solution carries text.
using SolverUno;
using SolverUno.Tasks;

internal static partial class Examples
{
    public static TaskRequest ImageToTextTask()
    {
        var args = Environment.GetCommandLineArgs();
        if (args.Length > 2)
        {
            return ImageToText.FromBytes(File.ReadAllBytes(args[2]));
        }

        return new ImageToText
        {
            Body = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mNkYAAAAAYAAjCB0C8AAAAASUVORK5CYII=",
        };
    }
}
