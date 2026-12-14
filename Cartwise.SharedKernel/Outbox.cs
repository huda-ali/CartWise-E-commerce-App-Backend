namespace Cartwise.SharedKernel;

/// <summary>
/// Carries a reliable event envelope to a transactional outbox.
/// </summary>
public sealed record OutboxMessage(
    Guid Id,
    string AggregateType,
    Guid AggregateId,
    string EventType,
    string Payload,
    DateTimeOffset CreatedAt);

/// <summary>
/// Keeps outbox persistence behind a framework-free contract.
/// </summary>
public interface IOutbox
{
    Task AddAsync(
        OutboxMessage message,
        CancellationToken cancellationToken = default);
}
