namespace ArielEspinoza.Results;

/// <summary>
/// Outcome of an operation that produces a <typeparamref name="T"/>: either a success carrying the value, or a
/// failure described by an <see cref="ArielEspinoza.Results.Error"/>.
/// </summary>
/// <typeparam name="T">Type of the value a success carries.</typeparam>
/// <remarks>
/// Values and errors convert implicitly, so a method returning <see cref="Result{T}"/> can <c>return user;</c>
/// or <c>return Error.NotFound(...)</c> directly.
/// </remarks>
public sealed record Result<T> : Result
{
    private readonly T? _value;

    /// <summary>The value produced by a successful operation.</summary>
    /// <exception cref="InvalidOperationException">The result is a failure.</exception>
    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("Cannot access the value of a failed result.");

    internal Result(T? value, bool isSuccess, Error error) : base(isSuccess, error)
    {
        _value = value;
    }

    /// <summary>Runs <paramref name="onSuccess"/> with the value, or <paramref name="onFailure"/>, depending on the outcome.</summary>
    /// <typeparam name="TOut">Type both branches produce.</typeparam>
    /// <param name="onSuccess">Called with the value when the result is a success.</param>
    /// <param name="onFailure">Called with this result when it is a failure.</param>
    /// <returns>The value returned by the branch that ran.</returns>
    public TOut Match<TOut>(Func<T, TOut> onSuccess, Func<Result, TOut> onFailure) =>
        IsSuccess ? onSuccess(Value) : onFailure(this);

    /// <summary>Converts a value into a successful result.</summary>
    /// <param name="value">The value produced by the operation.</param>
    public static implicit operator Result<T>(T value) => Success(value);

    /// <summary>Converts an error into a failed result.</summary>
    /// <param name="error">The cause of the failure.</param>
    public static implicit operator Result<T>(Error error) => Failure<T>(error);

    /// <summary>Converts errors into a failed result whose error is a <see cref="ValidationError"/>.</summary>
    /// <param name="errors">The individual errors; must not be empty.</param>
    public static implicit operator Result<T>(Error[] errors) => Failure<T>(errors);
}