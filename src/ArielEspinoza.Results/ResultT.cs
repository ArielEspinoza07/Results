namespace ArielEspinoza.Results;

public sealed record Result<T> : Result
{
    private readonly T? _value;

    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("Cannot access the value of a failed result.");

    internal Result(T? value, bool isSuccess, Error error) : base(isSuccess, error)
    {
        _value = value;
    }

    public TOut Match<TOut>(Func<T, TOut> onSuccess, Func<Result, TOut> onFailure) =>
        IsSuccess ? onSuccess(Value) : onFailure(this);

    public static implicit operator Result<T>(T value) => Success(value);
    public static implicit operator Result<T>(Error error) => Failure<T>(error);
    public static implicit operator Result<T>(Error[] errors) => Failure<T>(errors);
}