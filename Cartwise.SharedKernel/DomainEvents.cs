namespace Cartwise.SharedKernel;

/// <summary>
/// Identifies occurrences that modules can publish without coupling to a bus.
/// </summary>
public interface IDomainEvent
{
    DateTimeOffset OccurredAt { get; }
}

/// <summary>
/// Lets modules publish occurrences through a replaceable contract.
/// </summary>
public interface IEventPublisher
{
    Task PublishAsync(
        IDomainEvent domainEvent,
        CancellationToken cancellationToken = default);
}
