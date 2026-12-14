namespace Cartwise.SharedKernel;

/// <summary>
/// Prevents identifiers from one entity type being used for another.
/// </summary>
public readonly record struct Id<T>
{
    public Id(Guid value)
    {
        Value = value;
    }

    public Guid Value { get; }

    public static Id<T> Empty => new(Guid.Empty);

    public static Id<T> New() => new(Guid.CreateVersion7());
}
