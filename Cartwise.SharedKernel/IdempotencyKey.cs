namespace Cartwise.SharedKernel;

/// <summary>
/// Keeps retry identity opaque and validated.
/// </summary>
public readonly record struct IdempotencyKey
{
    public const int MaximumLength = 128;

    public IdempotencyKey(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("An idempotency key is required.", nameof(value));
        }

        if (value.Length > MaximumLength)
        {
            throw new ArgumentException(
                $"An idempotency key cannot exceed {MaximumLength} characters.",
                nameof(value));
        }

        if (value != value.Trim() || value.Any(char.IsControl))
        {
            throw new ArgumentException(
                "An idempotency key cannot contain surrounding whitespace or control characters.",
                nameof(value));
        }

        Value = value;
    }

    public string Value { get; }

    public override string ToString() => Value;
}
