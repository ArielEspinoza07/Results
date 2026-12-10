namespace ArielEspinoza.Results;

public record ErrorType(string Name, int StatusCode)
{
    private const int MinErrorStatusCode = 400;
    private const int MaxErrorStatusCode = 599;

    public static readonly ErrorType Failure = new(nameof(Failure), 500);
    public static readonly ErrorType Validation = new(nameof(Validation), 400);
    public static readonly ErrorType NotFound = new(nameof(NotFound), 404);
    public static readonly ErrorType Unauthorized = new(nameof(Unauthorized), 401);
    public static readonly ErrorType Forbidden = new(nameof(Forbidden), 403);
    public static readonly ErrorType Conflict = new(nameof(Conflict), 409);

    // Validated on construction and on 'with': an error type always describes a client or server error.
    public string Name { get; init => field = ValidateName(value); } = ValidateName(Name);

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