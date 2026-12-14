using Cartwise.SharedKernel;
using FsCheck;
using FsCheck.Fluent;
using FsCheck.Xunit;

namespace Cartwise.SharedKernel.Tests;

public sealed class MoneyTests
{
    [Fact]
    public void ConstructorPreservesAmountAndCurrency()
    {
        var money = new Money(125, Currency.EGP);

        Assert.Equal(125, money.AmountMinor);
        Assert.Equal(Currency.EGP, money.Currency);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(long.MinValue)]
    [InlineData(long.MaxValue)]
    public void ConstructorAcceptsEveryAmountBoundary(long amount)
    {
        var money = new Money(amount, Currency.USD);

        Assert.Equal(amount, money.AmountMinor);
    }

    [Fact]
    public void AddCombinesMinorUnitsInTheSameCurrency()
    {
        var left = new Money(125, Currency.EGP);
        var right = new Money(75, Currency.EGP);

        var result = left + right;

        Assert.Equal(new Money(200, Currency.EGP), result);
    }

    [Fact]
    public void AddSupportsZeroAndNegativeAmounts()
    {
        var left = new Money(-75, Currency.USD);
        var right = new Money(0, Currency.USD);

        var result = left.Add(right);

        Assert.Equal(new Money(-75, Currency.USD), result);
    }

    [Fact]
    public void AddRejectsCurrencyMismatch()
    {
        var left = new Money(100, Currency.EGP);
        var right = new Money(100, Currency.USD);

        Assert.Throws<InvalidOperationException>(() => left.Add(right));
    }

    [Fact]
    public void AdditionOperatorRejectsCurrencyMismatch()
    {
        var left = new Money(100, Currency.EGP);
        var right = new Money(100, Currency.USD);

        Assert.Throws<InvalidOperationException>(() => _ = left + right);
    }

    [Fact]
    public void AddThrowsOnOverflow()
    {
        var left = new Money(long.MaxValue, Currency.USD);
        var right = new Money(1, Currency.USD);

        Assert.Throws<OverflowException>(() => left.Add(right));
    }

    [Fact]
    public void SubtractRemovesMinorUnitsInTheSameCurrency()
    {
        var left = new Money(125, Currency.EGP);
        var right = new Money(75, Currency.EGP);

        var result = left - right;

        Assert.Equal(new Money(50, Currency.EGP), result);
    }

    [Fact]
    public void SubtractSupportsZeroAndNegativeAmounts()
    {
        var left = new Money(-75, Currency.USD);
        var right = new Money(0, Currency.USD);

        var result = left.Subtract(right);

        Assert.Equal(new Money(-75, Currency.USD), result);
    }

    [Fact]
    public void SubtractRejectsCurrencyMismatch()
    {
        var left = new Money(100, Currency.EGP);
        var right = new Money(100, Currency.USD);

        Assert.Throws<InvalidOperationException>(() => left.Subtract(right));
    }

    [Fact]
    public void SubtractionOperatorRejectsCurrencyMismatch()
    {
        var left = new Money(100, Currency.EGP);
        var right = new Money(100, Currency.USD);

        Assert.Throws<InvalidOperationException>(() => _ = left - right);
    }

    [Fact]
    public void SubtractThrowsOnOverflow()
    {
        var left = new Money(long.MinValue, Currency.USD);
        var right = new Money(1, Currency.USD);

        Assert.Throws<OverflowException>(() => left.Subtract(right));
    }

    [Fact]
    public void MultiplyUsesAnIntegerMultiplier()
    {
        var money = new Money(125, Currency.EGP);

        var result = money * 4;

        Assert.Equal(new Money(500, Currency.EGP), result);
    }

    [Fact]
    public void MultiplyPreservesANegativeAmount()
    {
        var money = new Money(-125, Currency.EGP);

        var result = money * 4;

        Assert.Equal(new Money(-500, Currency.EGP), result);
    }

    [Fact]
    public void ReverseMultiplyUsesAnIntegerMultiplier()
    {
        var money = new Money(125, Currency.EGP);

        var result = 4 * money;

        Assert.Equal(new Money(500, Currency.EGP), result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    [InlineData(int.MaxValue)]
    public void MultiplyAcceptsEveryMultiplierBoundary(int multiplier)
    {
        var money = new Money(0, Currency.USD);

        var result = money.Multiply(multiplier);

        Assert.Equal(new Money(0, Currency.USD), result);
    }

    [Fact]
    public void MultiplyThrowsOnOverflow()
    {
        var money = new Money(long.MaxValue, Currency.USD);

        Assert.Throws<OverflowException>(() => money.Multiply(2));
    }

    [Fact]
    public void MoneyEqualityUsesAmountAndCurrency()
    {
        var first = new Money(100, Currency.USD);
        var same = new Money(100, Currency.USD);
        var differentAmount = new Money(101, Currency.USD);
        var differentCurrency = new Money(100, Currency.EGP);

        Assert.Equal(first, same);
        Assert.True(first == same);
        Assert.False(first != same);
        Assert.True(first.Equals(same));
        Assert.False(first.Equals(differentAmount));
        Assert.False(first.Equals(differentCurrency));
        Assert.True(first != differentAmount);
        Assert.False(first.Equals((object)differentAmount));
        Assert.Equal(first.GetHashCode(), same.GetHashCode());
        Assert.Contains("100", first.ToString());
    }

    [Property]
    public Property AdditionIsCommutative()
    {
        var money = Arb.From(SafeMoney());

        return Prop.ForAll(money, money, (left, right) =>
            left + right == right + left);
    }

    [Property]
    public Property SubtractingWhatWasAddedReturnsTheOriginalAmount()
    {
        var money = Arb.From(SafeMoney());

        return Prop.ForAll(money, money, (original, added) =>
            (original + added) - added == original);
    }

    [Property]
    public Property MultiplyingByOneChangesNothing()
    {
        var money = Arb.From(SafeMoney());

        return Prop.ForAll(money, value =>
            value * 1 == value);
    }

    [Property]
    public Property SumIsIndependentOfOrder()
    {
        var money = Arb.From(SafeMoney());
        var moneyList = Arb.From(Gen.ListOf(money.Generator).Select(items => items.Take(20).ToList()));

        return Prop.ForAll(moneyList, items =>
        {
            var forward = items.Aggregate(new Money(0, Currency.USD), (sum, item) => sum + item);
            var reverse = items.AsEnumerable().Reverse()
                .Aggregate(new Money(0, Currency.USD), (sum, item) => sum + item);

            return forward == reverse;
        });
    }

    private static Gen<Money> SafeMoney() =>
        Gen.Choose(-1000, 1000).Select(amount => new Money(amount, Currency.USD));
}
