using Cartwise.SharedKernel;

namespace Cartwise.SharedKernel.Tests;

public sealed class PolicyServiceTests
{
    [Fact]
    public void PolicyContractReceivesTheRequestedAuthorizationContext()
    {
        var user = new object();
        var policy = new TestPolicyService();

        var allowed = policy.Can(user, "order:transition", "order");

        Assert.True(allowed);
        Assert.Same(user, policy.User);
        Assert.Equal("order:transition", policy.Action);
        Assert.Equal("order", policy.Resource);
    }

    [Fact]
    public void PolicyContractCanReturnFalse()
    {
        var policy = new TestPolicyService { Allow = false };

        var allowed = policy.Can(new object(), "order:transition", "order");

        Assert.False(allowed);
    }

    private sealed class TestPolicyService : IPolicyService
    {
        public bool Allow { get; init; } = true;

        public object? User { get; private set; }

        public string? Action { get; private set; }

        public string? Resource { get; private set; }

        public bool Can(object user, string action, string resource)
        {
            User = user;
            Action = action;
            Resource = resource;
            return Allow;
        }
    }
}
