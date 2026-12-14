namespace Cartwise.SharedKernel;

/// <summary>
/// Keeps expected failure categories distinct without coupling them to HTTP status codes.
/// </summary>
public enum ErrorType
{
    Validation,
    NotFound,
    Conflict,
    Unauthorized,
    Unexpected
}

/// <summary>
/// Carries an expected failure across module boundaries without throwing.
/// </summary>
public readonly record struct Error
{
    public Error(string code, string message, ErrorType type)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("An error code is required.", nameof(code));
        }

        if (string.IsNullOrWhiteSpace(message))
        {
            throw new ArgumentException("An error message is required.", nameof(message));
        }

        Code = code;
        Message = message;
        Type = type;
    }

    public string Code { get; }

    public string Message { get; }

    public ErrorType Type { get; }
}
