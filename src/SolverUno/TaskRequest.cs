namespace SolverUno;

/// <summary>
/// A solve request: the captcha type slug plus its parameters with wire names.
/// Use a builder from <see cref="SolverUno.Tasks"/> or <see cref="Raw"/>.
/// </summary>
public abstract record TaskRequest
{
    /// <summary>The captcha type slug, for example <c>turnstile</c>.</summary>
    public abstract string Type { get; }

    /// <summary>The parameters with their wire names, in wire order. Unset optionals are absent.</summary>
    public abstract IReadOnlyDictionary<string, object?> ToParams();

    /// <summary>A request from a type slug and a parameter map with wire names. Null values are dropped.</summary>
    public static TaskRequest Raw(string type, IReadOnlyDictionary<string, object?>? parameters = null) =>
        new RawTaskRequest(type, parameters ?? new Dictionary<string, object?>());

    /// <summary>Builds an ordered parameter map, leaving out null values.</summary>
    protected static IReadOnlyDictionary<string, object?> Params(params (string Name, object? Value)[] items)
    {
        var map = new Dictionary<string, object?>(items.Length);
        foreach (var (name, value) in items)
        {
            if (value is not null)
            {
                map[name] = value;
            }
        }

        return map;
    }
}

internal sealed record RawTaskRequest(string RawType, IReadOnlyDictionary<string, object?> Parameters) : TaskRequest
{
    public override string Type => RawType;

    public override IReadOnlyDictionary<string, object?> ToParams() => Parameters;
}
