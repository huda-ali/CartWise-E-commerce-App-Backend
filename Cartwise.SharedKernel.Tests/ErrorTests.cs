using Cartwise.SharedKernel;

namespace Cartwise.SharedKernel.Tests;

public sealed class ErrorTests
{
    [Fact]
    public void ConstructorCarriesCodeMessageAndType()
    {
        var error = new Error(
            "INSUFFICIENT_STOCK",
            "The requested quantity is unavailable.",
            ErrorType.Conflict);

        Assert.Equal("INSUFFICIENT_STOCK", error.Code);
        Assert.Equal("The requested quantity is unavailable.", error.Message);
        Assert.Equal(ErrorType.Conflict, error.Type);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void ConstructorRejectsMissingOrBlankCode(string? code)
    {
        Assert.Throws<ArgumentException>(() =>
            new Error(code!, "A message.", ErrorType.Validation));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void ConstructorRejectsMissingOrBlankMessage(string? message)
    {
        Assert.Throws<ArgumentException>(() =>
            new Error("CODE", message!, ErrorType.Validation));
    }

    [Theory]
    [InlineData(ErrorType.Validation)]
    [InlineData(ErrorType.NotFound)]
    [InlineData(ErrorType.Conflict)]
    [InlineData(ErrorType.Unauthorized)]
    [InlineData(ErrorType.Unexpected)]
    public void ConstructorAcceptsEveryErrorType(ErrorType type)
    {
        var error = new Error("CODE", "Message.", type);

        Assert.Equal(type, error.Type);
    }

    [Fact]
    public void ErrorTypeHasEveryExpectedValue()
    {
        Assert.Equal(
            new[] { "Validation", "NotFound", "Conflict", "Unauthorized", "Unexpected" },
            Enum.GetNames<ErrorType>());
    }

    [Fact]
    public void EqualityUsesCodeMessageAndType()
    {
        var first = new Error("CODE", "Message.", ErrorType.Validation);
        var same = new Error("CODE", "Message.", ErrorType.Validation);
        var different = new Error("CODE", "Message.", ErrorType.NotFound);

        Assert.Equal(first, same);
        Assert.True(first == same);
        Assert.False(first != same);
        Assert.True(first.Equals(same));
        Assert.False(first.Equals(different));
        Assert.False(first.Equals((object)different));
        Assert.True(first != different);
        Assert.Equal(first.GetHashCode(), same.GetHashCode());
        Assert.Contains("CODE", first.ToString());
    }
}
