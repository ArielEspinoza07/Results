namespace ArielEspinoza.Results;

public record Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error Error { get; }

    // Derived from Error instead of stored: record equality would compare a stored list by reference.
    public IReadOnlyList<Error> Errors => IsSuccess
        ? []
        : Error is ValidationError validationError
            ? validationError.Errors
            : [Error];

    protected Result(bool isSuccess, Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        if (isSuccess && error != Error.None)
            throw new ArgumentException("A successful result cannot carry an error.", nameof(error));

        // Errors compare by value, so any error with an empty code and message equals Error.None.
        if (!isSuccess && error == Error.None)
            throw new ArgumentException(
                "A failed result requires an error. Error.None, or an error with an empty code and message, "
                + "cannot describe a failure.",
                nameof(error));

        IsSuccess = isSuccess;
        Error = error;
    }

    public static Result Success() => new(true, Error.None);
    public static Result Failure(Error error) => new(false, error);
    public static Result Failure(IReadOnlyList<Error> errors) => new(false, new ValidationError(errors));

    public static Result<T> Success<T>(T value) => new(value, true, Error.None);
    public static Result<T> Failure<T>(Error error) => new(default, false, error);
    public static Result<T> Failure<T>(IReadOnlyList<Error> errors) => new(default, false, new ValidationError(errors));

    public TOut Match<TOut>(Func<TOut> onSuccess, Func<Result, TOut> onFailure) =>
        IsSuccess ? onSuccess() : onFailure(this);

    public static implicit operator Result(Error error) => Failure(error);
    public static implicit operator Result(Error[] errors) => Failure(errors);
}