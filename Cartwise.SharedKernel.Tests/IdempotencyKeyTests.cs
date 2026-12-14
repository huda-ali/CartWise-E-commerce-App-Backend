using Cartwise.SharedKernel;

namespace Cartwise.SharedKernel.Tests;

public sealed class IdempotencyKeyTests
{
    [Fact]
    public void ConstructorPreservesAValidKey()
    {
        var key = new IdempotencyKey("checkout-123");

        Assert.Equal("checkout-123", key.Value);
        Assert.Equal("checkout-123", key.ToString());
    }

    [Fact]
    public void ConstructorAcceptsOneCharacter()
    {
        var key = new IdempotencyKey("x");

        Assert.Equal("x", key.Value);
    }

    [Fact]
    public void ConstructorAcceptsMaximumLength()
    {
        var value = new string('x', IdempotencyKey.MaximumLength);

        var key = new IdempotencyKey(value);

        Assert.Equal(value, key.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    [InlineData(" key")]
    [InlineData("key ")]
    [InlineData("key\n")]
    [InlineData("key\0")]
    public void ConstructorRejectsMissingOrInvalidKeys(string? value)
    {
        Assert.Throws<ArgumentException>(() => new IdempotencyKey(value!));
    }

    [Fact]
    public void ConstructorRejectsAKeyLongerThanMaximumLength()
    {
        var value = new string('x', IdempotencyKey.MaximumLength + 1);

        Assert.Throws<ArgumentException>(() => new IdempotencyKey(value));
    }

    [Fact]
    public void MaximumLengthIsOneHundredTwentyEight()
    {
        Assert.Equal(128, IdempotencyKey.MaximumLength);
    }

    [Fact]
    public void EqualityUsesTheKeyValue()
    {
        var first = new IdempotencyKey("checkout-123");
        var same = new IdempotencyKey("checkout-123");
        var different = new IdempotencyKey("checkout-456");

        Assert.Equal(first, same);
        Assert.True(first == same);
        Assert.False(first != same);
        Assert.True(first.Equals(same));
        Assert.False(first.Equals(different));
        Assert.False(first.Equals((object)different));
        Assert.True(first != different);
        Assert.Equal(first.GetHashCode(), same.GetHashCode());
    }
}
