namespace Cartwise.SharedKernel;

/// <summary>
/// Keeps pagination boundaries consistent across modules.
/// </summary>
public readonly record struct PageRequest
{
    public const int MinimumPage = 1;
    public const int MinimumSize = 1;
    public const int MaximumSize = 100;

    public PageRequest(int page, int size)
    {
        if (page < MinimumPage)
        {
            throw new ArgumentOutOfRangeException(
                nameof(page),
                page,
                $"Page must be at least {MinimumPage}.");
        }

        if (size is < MinimumSize or > MaximumSize)
        {
            throw new ArgumentOutOfRangeException(
                nameof(size),
                size,
                $"Size must be between {MinimumSize} and {MaximumSize}.");
        }

        Page = page;
        Size = size;
    }

    public int Page { get; }

    public int Size { get; }
}

/// <summary>
/// Keeps page data immutable while carrying the total count.
/// </summary>
public readonly record struct PageResult<T>
{
    private readonly IReadOnlyList<T> _items;

    public PageResult(
        IReadOnlyList<T> items,
        long totalCount,
        int page,
        int size)
    {
        ArgumentNullException.ThrowIfNull(items);

        if (totalCount < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(totalCount),
                totalCount,
                "Total count cannot be negative.");
        }

        if (page < PageRequest.MinimumPage)
        {
            throw new ArgumentOutOfRangeException(
                nameof(page),
                page,
                $"Page must be at least {PageRequest.MinimumPage}.");
        }

        if (size is < PageRequest.MinimumSize or > PageRequest.MaximumSize)
        {
            throw new ArgumentOutOfRangeException(
                nameof(size),
                size,
                $"Size must be between {PageRequest.MinimumSize} and {PageRequest.MaximumSize}.");
        }

        _items = Array.AsReadOnly(items.ToArray());
        TotalCount = totalCount;
        Page = page;
        Size = size;
    }

    public IReadOnlyList<T> Items => _items;

    public long TotalCount { get; }

    public int Page { get; }

    public int Size { get; }
}
