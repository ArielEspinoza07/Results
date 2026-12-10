namespace ArielEspinoza.Results;

/// <summary>
/// Describes why an operation failed: a stable code for programs, a message for people and a type that
/// classifies the failure (and maps it to an HTTP status code).
/// </summary>
/// <param name="Code">Stable identifier of the error, e.g. <c>"Users.NotFound"</c>.</param>
/// <param name="Message">Human-readable description of the error.</param>
/// <param name="Type">Category of the error; see <see cref="ErrorType"/> for the built-in ones.</param>
public record Error(string Code, string Message, ErrorType Type)
{
    /// <summary>
    /// The absence of an error, carried by successful results. Errors compare by value, so any error with an
    /// empty code and message equals <see cref="None"/> and cannot describe a failure.
    /// </summary>
    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.Failure);

    /// <summary>Creates an error of type <see cref="ErrorType.Failure"/>.</summary>
    /// <param name="code">Stable identifier of the error.</param>
    /// <param name="message">Human-readable description of the error.</param>
    public Error(string code, string message) : this(code, message, ErrorType.Failure) { }

    /// <summary>Creates an unexpected failure (<see cref="ErrorType.Failure"/>, HTTP 500).</summary>
    /// <param name="code">Stable identifier of the error.</param>
    /// <param name="message">Human-readable description of the error.</param>
    public static Error Failure(string code, string message) => new(code, message, ErrorType.Failure);

    /// <summary>
    /// Creates a validation error (<see cref="ErrorType.Validation"/>, HTTP 400). Use the name of the invalid
    /// field as <paramref name="code"/> so problem details group messages per field.
    /// </summary>
    /// <param name="code">Stable identifier of the error, usually the invalid field.</param>
    /// <param name="message">Human-readable description of the error.</param>
    public static Error Validation(string code, string message) => new(code, message, ErrorType.Validation);

    /// <summary>Creates an error for a missing resource (<see cref="ErrorType.NotFound"/>, HTTP 404).</summary>
    /// <param name="code">Stable identifier of the error.</param>
    /// <param name="message">Human-readable description of the error.</param>
    public static Error NotFound(string code, string message) => new(code, message, ErrorType.NotFound);

    /// <summary>Creates an error for a missing or invalid identity (<see cref="ErrorType.Unauthorized"/>, HTTP 401).</summary>
    /// <param name="code">Stable identifier of the error.</param>
    /// <param name="message">Human-readable description of the error.</param>
    public static Error Unauthorized(string code, string message) => new(code, message, ErrorType.Unauthorized);

    /// <summary>Creates an error for an operation the caller may not perform (<see cref="ErrorType.Forbidden"/>, HTTP 403).</summary>
    /// <param name="code">Stable identifier of the error.</param>
    /// <param name="message">Human-readable description of the error.</param>
    public static Error Forbidden(string code, string message) => new(code, message, ErrorType.Forbidden);

    /// <summary>Creates an error for a conflict with the current state (<see cref="ErrorType.Conflict"/>, HTTP 409).</summary>
    /// <param name="code">Stable identifier of the error.</param>
    /// <param name="message">Human-readable description of the error.</param>
    public static Error Conflict(string code, string message) => new(code, message, ErrorType.Conflict);
}