namespace Cartwise.SharedKernel;

/// <summary>
/// Keeps integer monetary arithmetic currency-safe without conversion.
/// </summary>
public readonly record struct Money
{
    public Money(long amountMinor, Currency currency)
    {
        AmountMinor = amountMinor;
        Currency = currency;
    }

    public long AmountMinor { get; }

    public Currency Currency { get; }

    public static Money operator +(Money left, Money right) => left.Add(right);

    public static Money operator -(Money left, Money right) => left.Subtract(right);

    public static Money operator *(Money money, int multiplier) =>
        money.Multiply(multiplier);

    public static Money operator *(int multiplier, Money money) =>
        money.Multiply(multiplier);

    /// <summary>
    /// Adds another amount after verifying that both amounts use the same currency.
    /// </summary>
    public Money Add(Money other)
    {
        EnsureSameCurrency(other);
        return new Money(checked(AmountMinor + other.AmountMinor), Currency);
    }

    /// <summary>
    /// Subtracts another amount after verifying that both amounts use the same currency.
    /// </summary>
    public Money Subtract(Money other)
    {
        EnsureSameCurrency(other);
        return new Money(checked(AmountMinor - other.AmountMinor), Currency);
    }

    /// <summary>
    /// Multiplies this amount by an integer multiplier.
    /// </summary>
    public Money Multiply(int multiplier)
    {
        return new Money(checked(AmountMinor * multiplier), Currency);
    }

    private void EnsureSameCurrency(Money other)
    {
        if (Currency != other.Currency)
        {
            throw new InvalidOperationException(
                $"Cannot perform arithmetic between {Currency.Code} and {other.Currency.Code}.");
        }
    }
}
