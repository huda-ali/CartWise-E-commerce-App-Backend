using Cartwise.SharedKernel;

namespace Cartwise.SharedKernel.Tests;

public sealed class OutboxTests
{
    [Fact]
    public void OutboxMessageConstructorPreservesEveryProperty()
    {
        var message = CreateMessage();

        Assert.Equal(Guid.Parse("11111111-1111-1111-1111-111111111111"), message.Id);
        Assert.Equal("Order", message.AggregateType);
        Assert.Equal(Guid.Parse("22222222-2222-2222-2222-222222222222"), message.AggregateId);
        Assert.Equal("OrderCreated", message.EventType);
        Assert.Equal("{}", message.Payload);
        Assert.Equal(DateTimeOffset.UnixEpoch, message.CreatedAt);
    }

    [Fact]
    public void OutboxMessageEqualityUsesEveryProperty()
    {
        var first = CreateMessage();
        var same = CreateMessage();
        var different = first with { Payload = "{\"changed\":true}" };

        Assert.Equal(first, same);
        Assert.True(first == same);
        Assert.False(first != same);
        Assert.True(first.Equals(same));
        Assert.False(first.Equals(different));
        Assert.False(first.Equals((object)different));
        Assert.True(first != different);
        Assert.Equal(first.GetHashCode(), same.GetHashCode());
        Assert.Contains("OrderCreated", first.ToString());
    }

    [Fact]
    public void OutboxMessageDeconstructsEveryProperty()
    {
        var message = CreateMessage();

        var (id, aggregateType, aggregateId, eventType, payload, createdAt) = message;

        Assert.Equal(message.Id, id);
        Assert.Equal(message.AggregateType, aggregateType);
        Assert.Equal(message.AggregateId, aggregateId);
        Assert.Equal(message.EventType, eventType);
        Assert.Equal(message.Payload, payload);
        Assert.Equal(message.CreatedAt, createdAt);
    }

    [Fact]
    public async Task OutboxAddsTheProvidedMessage()
    {
        var message = CreateMessage();
        var outbox = new TestOutbox();

        await outbox.AddAsync(message);

        Assert.Equal(message, outbox.AddedMessage);
    }

    [Fact]
    public async Task OutboxForwardsTheCancellationToken()
    {
        var message = CreateMessage();
        var outbox = new TestOutbox();
        using var cancellationSource = new CancellationTokenSource();

        await outbox.AddAsync(message, cancellationSource.Token);

        Assert.Equal(cancellationSource.Token, outbox.CancellationToken);
    }

    private static OutboxMessage CreateMessage() =>
        new(
            Guid.Parse("11111111-1111-1111-1111-111111111111"),
            "Order",
            Guid.Parse("22222222-2222-2222-2222-222222222222"),
            "OrderCreated",
            "{}",
            DateTimeOffset.UnixEpoch);

    private sealed class TestOutbox : IOutbox
    {
        public OutboxMessage? AddedMessage { get; private set; }

        public CancellationToken CancellationToken { get; private set; }

        public Task AddAsync(
            OutboxMessage message,
            CancellationToken cancellationToken = default)
        {
            AddedMessage = message;
            CancellationToken = cancellationToken;
            return Task.CompletedTask;
        }
    }
}
