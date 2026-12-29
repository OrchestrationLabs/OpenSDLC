namespace OpenSDLC.SharedKernel;

/// <summary>The outcome of an action that may be refused. Exactly one of the value and the refusal is set.</summary>
public sealed class Result<TValue, TRefusal>
    where TValue : class
    where TRefusal : struct, Enum
{
    private Result(TValue? value, TRefusal? refusal)
    {
        Value = value;
        Refusal = refusal;
    }

    public TValue? Value { get; }

    public TRefusal? Refusal { get; }

    public static implicit operator Result<TValue, TRefusal>(TValue value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new(value, null);
    }

    public static implicit operator Result<TValue, TRefusal>(TRefusal refusal) => new(null, refusal);
}
