using Cartwise.SharedKernel;

namespace Cartwise.SharedKernel.Tests;

public sealed class DomainEventsTests
{
    [Fact]
    public void DomainEventExposesItsOccurrenceTime()
    {
        var occurredAt = DateTimeOffset.UnixEpoch;
        var domainEvent = new TestDomainEvent(occurredAt);

        Assert.Equal(occurredAt, domainEvent.OccurredAt);
    }

    [Fact]
    public async Task EventPublisherPublishesTheProvidedEvent()
    {
        var domainEvent = new TestDomainEvent(DateTimeOffset.UnixEpoch);
        var publisher = new TestEventPublisher();

        await publisher.PublishAsync(domainEvent);

        Assert.Same(domainEvent, publisher.PublishedEvent);
    }

    [Fact]
    public async Task EventPublisherForwardsTheCancellationToken()
    {
        var domainEvent = new TestDomainEvent(DateTimeOffset.UnixEpoch);
        var publisher = new TestEventPublisher();
        using var cancellationSource = new CancellationTokenSource();

        await publisher.PublishAsync(domainEvent, cancellationSource.Token);

        Assert.Equal(cancellationSource.Token, publisher.CancellationToken);
    }

    private sealed record TestDomainEvent(DateTimeOffset OccurredAt) : IDomainEvent;

    private sealed class TestEventPublisher : IEventPublisher
    {
        public IDomainEvent? PublishedEvent { get; private set; }

        public CancellationToken CancellationToken { get; private set; }

        public Task PublishAsync(
            IDomainEvent domainEvent,
            CancellationToken cancellationToken = default)
        {
            PublishedEvent = domainEvent;
            CancellationToken = cancellationToken;
            return Task.CompletedTask;
        }
    }
}
