namespace ArielEspinoza.Results;

/// <summary>
/// Outcome of an operation that produces no value: either a success, or a failure described by an
/// <see cref="ArielEspinoza.Results.Error"/>. Use <see cref="Result{T}"/> when a success carries a value.
/// </summary>
/// <remarks>
/// Results compare by value. Errors convert implicitly, so a method returning <see cref="Result"/> can
/// <c>return Error.NotFound(...)</c> or <c>return errors;</c> directly.
/// </remarks>
public record Result
{
    /// <summary>Whether the operation succeeded.</summary>
    public bool IsSuccess { get; }

    /// <summary>Whether the operation failed.</summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>
    /// The error that caused the failure, or <see cref="ArielEspinoza.Results.Error.None"/> on success.
    /// A failure with several errors carries a <see cref="ValidationError"/>; see <see cref="Errors"/>.
    /// </summary>
    public Error Error { get; }

    /// <summary>
    /// Every error of the failure: the individual errors of a <see cref="ValidationError"/>, the single
    /// <see cref="Error"/> otherwise, and an empty list on success.
    /// </summary>
    // Derived from Error instead of stored: record equality would compare a stored list by reference.
    public IReadOnlyList<Error> Errors => IsSuccess
        ? []
        : Error is ValidationError validationError
            ? validationError.Errors
            : [Error];

    /// <summary>Creates a result, enforcing that only failures carry an error.</summary>
    /// <param name="isSuccess">Whether the operation succeeded.</param>
    /// <param name="error">
    /// <see cref="ArielEspinoza.Results.Error.None"/> for a success; the cause of the failure otherwise.
    /// </param>
    /// <exception cref="ArgumentNullException"><paramref name="error"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    /// A success carries an error, or a failure carries <see cref="ArielEspinoza.Results.Error.None"/>.
    /// </exception>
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

    /// <summary>Creates a successful result.</summary>
    public static Result Success() => new(true, Error.None);

    /// <summary>Creates a failed result.</summary>
    /// <param name="error">The cause of the failure.</param>
    /// <exception cref="ArgumentException"><paramref name="error"/> is <see cref="ArielEspinoza.Results.Error.None"/>.</exception>
    public static Result Failure(Error error) => new(false, error);

    /// <summary>Creates a failed result whose error is a <see cref="ValidationError"/> holding <paramref name="errors"/>.</summary>
    /// <param name="errors">The individual errors; nested validation errors are flattened.</param>
    /// <exception cref="ArgumentException"><paramref name="errors"/> is empty.</exception>
    public static Result Failure(IReadOnlyList<Error> errors) => new(false, new ValidationError(errors));

    /// <summary>Creates a successful result carrying <paramref name="value"/>.</summary>
    /// <typeparam name="T">Type of the value.</typeparam>
    /// <param name="value">The value produced by the operation.</param>
    public static Result<T> Success<T>(T value) => new(value, true, Error.None);

    /// <summary>Creates a failed result for an operation that would have produced a <typeparamref name="T"/>.</summary>
    /// <typeparam name="T">Type of the value a success would carry.</typeparam>
    /// <param name="error">The cause of the failure.</param>
    /// <exception cref="ArgumentException"><paramref name="error"/> is <see cref="ArielEspinoza.Results.Error.None"/>.</exception>
    public static Result<T> Failure<T>(Error error) => new(default, false, error);

    /// <summary>
    /// Creates a failed result for an operation that would have produced a <typeparamref name="T"/>, whose error
    /// is a <see cref="ValidationError"/> holding <paramref name="errors"/>.
    /// </summary>
    /// <typeparam name="T">Type of the value a success would carry.</typeparam>
    /// <param name="errors">The individual errors; nested validation errors are flattened.</param>
    /// <exception cref="ArgumentException"><paramref name="errors"/> is empty.</exception>
    public static Result<T> Failure<T>(IReadOnlyList<Error> errors) => new(default, false, new ValidationError(errors));

    /// <summary>Runs <paramref name="onSuccess"/> or <paramref name="onFailure"/> depending on the outcome.</summary>
    /// <typeparam name="TOut">Type both branches produce.</typeparam>
    /// <param name="onSuccess">Called when the result is a success.</param>
    /// <param name="onFailure">Called with this result when it is a failure.</param>
    /// <returns>The value returned by the branch that ran.</returns>
    public TOut Match<TOut>(Func<TOut> onSuccess, Func<Result, TOut> onFailure) =>
        IsSuccess ? onSuccess() : onFailure(this);

    /// <summary>Converts an error into a failed result.</summary>
    /// <param name="error">The cause of the failure.</param>
    public static implicit operator Result(Error error) => Failure(error);

    /// <summary>Converts errors into a failed result whose error is a <see cref="ValidationError"/>.</summary>
    /// <param name="errors">The individual errors; must not be empty.</param>
    public static implicit operator Result(Error[] errors) => Failure(errors);
}