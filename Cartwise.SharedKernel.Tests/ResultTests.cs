using Cartwise.SharedKernel;

namespace Cartwise.SharedKernel.Tests;

public sealed class ResultTests
{
    [Fact]
    public void SuccessCreatesASuccessfulResult()
    {
        var result = Result.Success();

        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Null(result.Error);
        Assert.NotEmpty(result.ToString());
    }

    [Fact]
    public void FailureCreatesAFailedResult()
    {
        var error = new Error("TEST_FAILURE", "Test failure.", ErrorType.Unexpected);

        var result = Result.Failure(error);

        Assert.False(result.IsSuccess);
        Assert.True(result.IsFailure);
        Assert.Equal(error, result.Error);
    }

    [Fact]
    public void ResultEqualityUsesSuccessAndError()
    {
        var error = new Error("TEST_FAILURE", "Test failure.", ErrorType.Unexpected);
        var first = Result.Failure(error);
        var same = Result.Failure(error);
        var different = Result.Success();

        Assert.Equal(first, same);
        Assert.True(first == same);
        Assert.False(first != same);
        Assert.True(first.Equals(same));
        Assert.False(first.Equals(different));
        Assert.False(first.Equals((object)different));
        Assert.True(first != different);
        Assert.Equal(first.GetHashCode(), same.GetHashCode());
    }

    [Fact]
    public void GenericSuccessCreatesASuccessfulResultWithAValue()
    {
        var result = Result<int>.Success(42);

        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Equal(42, result.Value);
        Assert.Null(result.Error);
        Assert.NotEmpty(result.ToString());
    }

    [Fact]
    public void GenericSuccessAcceptsNull()
    {
        var result = Result<string>.Success(null!);

        Assert.True(result.IsSuccess);
        Assert.Null(result.Value);
        Assert.Null(result.Error);
    }

    [Fact]
    public void GenericFailureCreatesAFailedResultWithoutAValue()
    {
        var error = new Error("TEST_FAILURE", "Test failure.", ErrorType.Unexpected);

        var result = Result<int>.Failure(error);

        Assert.False(result.IsSuccess);
        Assert.True(result.IsFailure);
        Assert.Equal(error, result.Error);
        Assert.Throws<InvalidOperationException>(() => result.Value);
    }

    [Fact]
    public void GenericResultEqualityUsesSuccessValueAndError()
    {
        var error = new Error("TEST_FAILURE", "Test failure.", ErrorType.Unexpected);
        var first = Result<int>.Failure(error);
        var same = Result<int>.Failure(error);
        var different = Result<int>.Success(42);

        Assert.Equal(first, same);
        Assert.True(first == same);
        Assert.False(first != same);
        Assert.True(first.Equals(same));
        Assert.False(first.Equals(different));
        Assert.False(first.Equals((object)different));
        Assert.True(first != different);
        Assert.Equal(first.GetHashCode(), same.GetHashCode());
    }

    [Fact]
    public void ErrorImplicitlyConvertsToGenericResult()
    {
        var error = new Error(
            "TEST_FAILURE",
            "Test failure.",
            ErrorType.Validation);

        Result<int> result = error;

        Assert.True(result.IsFailure);
        Assert.Equal(error, result.Error);
    }
}
