using System.Reflection;
using Cartwise.SharedKernel;

namespace Cartwise.SharedKernel.Tests;

public sealed class IdTests
{
    [Fact]
    public void ConstructorPreservesTheGuidValue()
    {
        var guid = Guid.Parse("11111111-1111-1111-1111-111111111111");

        var id = new Id<string>(guid);

        Assert.Equal(guid, id.Value);
    }

    [Fact]
    public void EmptyHasTheEmptyGuidValue()
    {
        Assert.Equal(Guid.Empty, Id<string>.Empty.Value);
    }

    [Fact]
    public void NewCreatesDistinctNonEmptyIds()
    {
        var first = Id<string>.New();
        var second = Id<string>.New();

        Assert.NotEqual(Guid.Empty, first.Value);
        Assert.NotEqual(Guid.Empty, second.Value);
        Assert.NotEqual(first, second);
        Assert.NotEqual(first.Value, second.Value);
    }

    [Fact]
    public void IdEqualityUsesTheGuidValue()
    {
        var guid = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var first = new Id<string>(guid);
        var same = new Id<string>(guid);
        var different = new Id<string>(Guid.Parse("22222222-2222-2222-2222-222222222222"));

        Assert.Equal(first, same);
        Assert.True(first == same);
        Assert.False(first != same);
        Assert.True(first.Equals(same));
        Assert.False(first.Equals(different));
        Assert.False(first.Equals((object)different));
        Assert.True(first != different);
        Assert.Equal(first.GetHashCode(), same.GetHashCode());
        Assert.Contains(guid.ToString(), first.ToString());
    }

    [Fact]
    public void IdDoesNotDefineAnImplicitOrExplicitGuidConversion()
    {
        var conversionMethods = typeof(Id<string>)
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Where(method => method.Name is "op_Implicit" or "op_Explicit")
            .ToArray();

        Assert.Empty(conversionMethods);
    }
}
