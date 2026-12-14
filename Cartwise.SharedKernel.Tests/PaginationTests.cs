using Cartwise.SharedKernel;

namespace Cartwise.SharedKernel.Tests;

public sealed class PaginationTests
{
    [Fact]
    public void ConstructorPreservesValidBounds()
    {
        var request = new PageRequest(3, 20);

        Assert.Equal(3, request.Page);
        Assert.Equal(20, request.Size);
        Assert.NotEmpty(request.ToString());
    }

    [Fact]
    public void ConstructorAcceptsMinimumBounds()
    {
        var request = new PageRequest(
            PageRequest.MinimumPage,
            PageRequest.MinimumSize);

        Assert.Equal(1, request.Page);
        Assert.Equal(1, request.Size);
    }

    [Fact]
    public void ConstructorAcceptsMaximumSize()
    {
        var request = new PageRequest(1, PageRequest.MaximumSize);

        Assert.Equal(100, request.Size);
    }

    [Theory]
    [InlineData(0, 20)]
    [InlineData(-1, 20)]
    [InlineData(int.MinValue, 20)]
    public void ConstructorRejectsPageZeroNegativeOrMinimum(int page, int size)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new PageRequest(page, size));
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(1, -1)]
    [InlineData(1, int.MinValue)]
    [InlineData(1, 101)]
    [InlineData(1, int.MaxValue)]
    public void ConstructorRejectsSizeOutsideTheSupportedRange(int page, int size)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new PageRequest(page, size));
    }

    [Fact]
    public void InvalidBoundsAreRejectedWithoutClamping()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new PageRequest(0, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PageRequest(1, 101));
    }

    [Fact]
    public void PageRequestConstantsExposeTheSupportedBounds()
    {
        Assert.Equal(1, PageRequest.MinimumPage);
        Assert.Equal(1, PageRequest.MinimumSize);
        Assert.Equal(100, PageRequest.MaximumSize);
    }

    [Fact]
    public void PageRequestEqualityUsesPageAndSize()
    {
        var first = new PageRequest(2, 20);
        var same = new PageRequest(2, 20);
        var different = new PageRequest(2, 21);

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
    public void PageResultConstructorCopiesAndPreservesItems()
    {
        var source = new List<int> { 1, 2 };

        var result = new PageResult<int>(source, 10, 1, 2);
        source.Add(3);

        Assert.Equal(new[] { 1, 2 }, result.Items);
        Assert.Equal(10, result.TotalCount);
        Assert.Equal(1, result.Page);
        Assert.Equal(2, result.Size);
        Assert.NotEmpty(result.ToString());
    }

    [Fact]
    public void PageResultItemsAreReadOnly()
    {
        var result = new PageResult<int>(new[] { 1 }, 1, 1, 1);
        var items = (IList<int>)result.Items;

        Assert.Throws<NotSupportedException>(() => items.Add(2));
    }

    [Fact]
    public void PageResultAcceptsEmptyItemsAndZeroTotalCount()
    {
        var result = new PageResult<int>(Array.Empty<int>(), 0, 1, 1);

        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
    }

    [Fact]
    public void PageResultAcceptsMaximumTotalCount()
    {
        var result = new PageResult<int>(Array.Empty<int>(), long.MaxValue, int.MaxValue, 100);

        Assert.Equal(long.MaxValue, result.TotalCount);
        Assert.Equal(int.MaxValue, result.Page);
        Assert.Equal(100, result.Size);
    }

    [Fact]
    public void PageResultRejectsNullItems()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new PageResult<int>(null!, 0, 1, 1));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(long.MinValue)]
    public void PageResultRejectsNegativeTotalCount(long totalCount)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new PageResult<int>(Array.Empty<int>(), totalCount, 1, 1));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void PageResultRejectsInvalidPage(int page)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new PageResult<int>(Array.Empty<int>(), 0, page, 1));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    [InlineData(101)]
    [InlineData(int.MaxValue)]
    public void PageResultRejectsInvalidSize(int size)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new PageResult<int>(Array.Empty<int>(), 0, 1, size));
    }

    [Fact]
    public void PageResultEqualityUsesItemsTotalCountPageAndSize()
    {
        var first = new PageResult<int>(new[] { 1, 2 }, 10, 1, 2);
        var same = first;
        var different = new PageResult<int>(new[] { 1, 2 }, 11, 1, 2);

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
