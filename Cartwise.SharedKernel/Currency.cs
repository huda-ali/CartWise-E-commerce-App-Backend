namespace Cartwise.SharedKernel;

/// <summary>
/// Keeps an ISO 4217 code and its minor-unit precision together so money stays currency-safe.
/// </summary>
public readonly record struct Currency
{
    private static readonly IReadOnlyDictionary<string, Currency> KnownCurrencies =
        new Dictionary<string, Currency>(StringComparer.OrdinalIgnoreCase)
        {
            [EGP.Code] = EGP,
            [EUR.Code] = EUR,
            [JPY.Code] = JPY,
            [KWD.Code] = KWD,
            [SAR.Code] = SAR,
            [USD.Code] = USD
        };

    /// <summary>
    /// Creates a currency from an ISO 4217 alpha code and minor-unit digits.
    /// </summary>
    public Currency(string code, int minorUnitDigits)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("A currency code is required.", nameof(code));
        }

        if (code.Length != 3 || code.Any(character => !char.IsAsciiLetter(character)))
        {
            throw new ArgumentException(
                "A currency code must contain exactly three ASCII letters.",
                nameof(code));
        }

        if (minorUnitDigits is < 0 or > 3)
        {
            throw new ArgumentOutOfRangeException(
                nameof(minorUnitDigits),
                "Minor-unit digits must be between 0 and 3.");
        }

        Code = code.ToUpperInvariant();
        MinorUnitDigits = minorUnitDigits;
    }

    public string Code { get; }

    public int MinorUnitDigits { get; }

    public static Currency EGP => new("EGP", 2);

    public static Currency EUR => new("EUR", 2);

    public static Currency JPY => new("JPY", 0);

    public static Currency KWD => new("KWD", 3);

    public static Currency SAR => new("SAR", 2);

    public static Currency USD => new("USD", 2);

    /// <summary>
    /// Finds a supported currency by its ISO 4217 alpha code.
    /// </summary>
    public static Currency FromCode(string code)
    {
        if (TryFromCode(code, out var currency))
        {
            return currency;
        }

        throw new ArgumentException($"Currency '{code}' is not supported.", nameof(code));
    }

    /// <summary>
    /// Attempts to find a supported currency by its ISO 4217 alpha code.
    /// </summary>
    public static bool TryFromCode(string code, out Currency currency)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            currency = default;
            return false;
        }

        return KnownCurrencies.TryGetValue(code.ToUpperInvariant(), out currency);
    }
}
