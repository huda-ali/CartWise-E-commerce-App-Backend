using Cartwise.SharedKernel;

namespace Cartwise.SharedKernel.Tests;

public sealed class CurrencyTests
{
    [Theory]
    [InlineData("EGP", 2)]
    [InlineData("EUR", 2)]
    [InlineData("JPY", 0)]
    [InlineData("KWD", 3)]
    [InlineData("SAR", 2)]
    [InlineData("USD", 2)]
    public void KnownCurrenciesExposeTheirCodesAndMinorUnitDigits(
        string code,
        int expectedMinorUnitDigits)
    {
        var currency = Currency.FromCode(code);

        Assert.Equal(code, currency.Code);
        Assert.Equal(expectedMinorUnitDigits, currency.MinorUnitDigits);
    }

    [Theory]
    [InlineData("EGP", 2)]
    [InlineData("EUR", 2)]
    [InlineData("JPY", 0)]
    [InlineData("KWD", 3)]
    [InlineData("SAR", 2)]
    [InlineData("USD", 2)]
    public void StaticCurrencyValuesExposeTheExpectedMinorUnitDigits(
        string code,
        int expectedMinorUnitDigits)
    {
        var currency = code switch
        {
            "EGP" => Currency.EGP,
            "EUR" => Currency.EUR,
            "JPY" => Currency.JPY,
            "KWD" => Currency.KWD,
            "SAR" => Currency.SAR,
            "USD" => Currency.USD,
            _ => throw new ArgumentOutOfRangeException(nameof(code))
        };

        Assert.Equal(code, currency.Code);
        Assert.Equal(expectedMinorUnitDigits, currency.MinorUnitDigits);
    }

    [Fact]
    public void ConstructorNormalizesAValidCode()
    {
        var currency = new Currency("usd", 2);

        Assert.Equal("USD", currency.Code);
        Assert.Equal(2, currency.MinorUnitDigits);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(3)]
    public void ConstructorAcceptsEverySupportedMinorUnitBoundary(int digits)
    {
        var currency = new Currency("USD", digits);

        Assert.Equal(digits, currency.MinorUnitDigits);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("US")]
    [InlineData("USDD")]
    [InlineData("U1D")]
    [InlineData("UéD")]
    public void ConstructorRejectsInvalidCurrencyCodes(string? code)
    {
        Assert.Throws<ArgumentException>(() => new Currency(code!, 2));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(4)]
    [InlineData(int.MinValue)]
    [InlineData(int.MaxValue)]
    public void ConstructorRejectsInvalidMinorUnitDigits(int digits)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Currency("USD", digits));
    }

    [Fact]
    public void FromCodeIsCaseInsensitive()
    {
        Assert.Equal(Currency.EGP, Currency.FromCode("egp"));
    }

    [Theory]
    [InlineData("XXX")]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void FromCodeRejectsUnsupportedOrMissingCodes(string? code)
    {
        Assert.Throws<ArgumentException>(() => Currency.FromCode(code!));
    }

    [Theory]
    [InlineData("USD")]
    [InlineData("usd")]
    public void TryFromCodeReturnsAKnownCurrency(string code)
    {
        var found = Currency.TryFromCode(code, out var currency);

        Assert.True(found);
        Assert.Equal(Currency.USD, currency);
    }

    [Theory]
    [InlineData("XXX")]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void TryFromCodeReturnsFalseAndDefaultForUnsupportedOrMissingCodes(string? code)
    {
        var found = Currency.TryFromCode(code!, out var currency);

        Assert.False(found);
        Assert.Equal(default, currency);
    }

    [Fact]
    public void CurrencyEqualityUsesCodeAndMinorUnitDigits()
    {
        var first = new Currency("USD", 2);
        var same = new Currency("usd", 2);
        var differentDigits = new Currency("USD", 3);

        Assert.Equal(first, same);
        Assert.True(first == same);
        Assert.False(first != same);
        Assert.True(first.Equals(same));
        Assert.False(first.Equals(differentDigits));
        Assert.False(first.Equals((object)differentDigits));
        Assert.True(first != differentDigits);
        Assert.Equal(first.GetHashCode(), same.GetHashCode());
        Assert.Contains("USD", first.ToString());
    }
}
