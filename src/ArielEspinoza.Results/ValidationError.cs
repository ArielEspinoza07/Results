using System.Collections.ObjectModel;

namespace ArielEspinoza.Results;

public sealed record ValidationError(IReadOnlyList<Error> Errors)
    : Error("Validation.General", "One or more validation errors occurred.", ErrorType.Validation)
{
    // Normalized on construction and on 'with', so the invariant cannot be bypassed:
    // at least one error, and nested validation errors flattened into field-level errors.
    public IReadOnlyList<Error> Errors { get; init => field = Normalize(value); } = Normalize(Errors);

    public static ValidationError FromResults(IEnumerable<Result> results) =>
        new([.. results.Where(r => r.IsFailure).SelectMany(r => r.Errors)]);

    // Records compare collections by reference; validation errors are equal when their errors are.
    public bool Equals(ValidationError? other) =>
        other is not null && base.Equals(other) && Errors.SequenceEqual(other.Errors);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(base.GetHashCode());
        foreach (var error in Errors)
            hash.Add(error);

        return hash.ToHashCode();
    }

    private static ReadOnlyCollection<Error> Normalize(IReadOnlyList<Error> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);

        Error[] flattened = [.. errors.SelectMany(e => e is ValidationError nested ? nested.Errors : [e])];

        return flattened.Length > 0
            ? Array.AsReadOnly(flattened)
            : throw new ArgumentException("A validation error requires at least one error.", nameof(errors));
    }
}