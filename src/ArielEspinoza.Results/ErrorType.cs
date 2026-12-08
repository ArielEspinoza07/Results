namespace ArielEspinoza.Results;

public record ErrorType(string Name, int StatusCode)
{
    public static readonly ErrorType Failure = new(nameof(Failure), 500);
    public static readonly ErrorType Validation = new(nameof(Validation), 400);
    public static readonly ErrorType NotFound = new(nameof(NotFound), 404);
    public static readonly ErrorType Unauthorized = new(nameof(Unauthorized), 401);
    public static readonly ErrorType Forbidden = new(nameof(Forbidden), 403);
    public static readonly ErrorType Conflict = new(nameof(Conflict), 409);
}