namespace ArielEspinoza.Results;

/// <summary>
/// Category of an <see cref="Error"/> and the HTTP status code it maps to. Works as an extensible smart enum:
/// use the built-in values or define your own, e.g. <c>new ErrorType("TooManyRequests", 429)</c>.
/// </summary>
/// <param name="Name">Name of the category; must not be empty.</param>
/// <param name="StatusCode">HTTP status code for the category; must be a client or server error (400-599).</param>
public record ErrorType(string Name, int StatusCode)
{
    private const int MinErrorStatusCode = 400;
    private const int MaxErrorStatusCode = 599;

    /// <summary>An unexpected failure (HTTP 500).</summary>
    public static readonly ErrorType Failure = new(nameof(Failure), 500);

    /// <summary>Invalid input (HTTP 400).</summary>
    public static readonly ErrorType Validation = new(nameof(Validation), 400);

    /// <summary>A missing resource (HTTP 404).</summary>
    public static readonly ErrorType NotFound = new(nameof(NotFound), 404);

    /// <summary>A missing or invalid identity (HTTP 401).</summary>
    public static readonly ErrorType Unauthorized = new(nameof(Unauthorized), 401);

    /// <summary>An operation the caller may not perform (HTTP 403).</summary>
    public static readonly ErrorType Forbidden = new(nameof(Forbidden), 403);

    /// <summary>A conflict with the current state (HTTP 409).</summary>
    public static readonly ErrorType Conflict = new(nameof(Conflict), 409);

    /// <summary>Name of the category.</summary>
    /// <exception cref="ArgumentException">Set to an empty or whitespace name, including through <c>with</c>.</exception>
    // Validated on construction and on 'with': an error type always describes a client or server error.
    public string Name { get; init => field = ValidateName(value); } = ValidateName(Name);

    /// <summary>HTTP status code for the category, between 400 and 599.</summary>
    /// <exception cref="ArgumentOutOfRangeException">Set outside 400-599, including through <c>with</c>.</exception>
    public int StatusCode { get; init => field = ValidateStatusCode(value); } = ValidateStatusCode(StatusCode);

    private static string ValidateName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return name;
    }

    private static int ValidateStatusCode(int statusCode)
    {
        if (statusCode is < MinErrorStatusCode or > MaxErrorStatusCode)
            throw new ArgumentOutOfRangeException(
                nameof(statusCode),
                statusCode,
                $"An error type status code must be between {MinErrorStatusCode} and {MaxErrorStatusCode}.");

        return statusCode;
    }
}