namespace Cartwise.SharedKernel;

/// <summary>
/// Keeps time-dependent behavior deterministic and testable.
/// </summary>
public interface IClock
{
    DateTimeOffset UtcNow { get; }
}

/// <summary>
/// Provides production UTC time without exposing direct system-clock calls to modules.
/// </summary>
public sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
