using System.Collections.ObjectModel;

namespace ArielEspinoza.Results;

/// <summary>
/// A failure made of several field-level errors, such as the result of validating a request.
/// Its own code is <c>"Validation.General"</c>; the individual errors are in <see cref="Errors"/>.
/// </summary>
/// <param name="Errors">The individual errors; must not be empty. Nested validation errors are flattened.</param>
public sealed record ValidationError(IReadOnlyList<Error> Errors)
    : Error("Validation.General", "One or more validation errors occurred.", ErrorType.Validation)
{
    /// <summary>
    /// The individual errors, never empty and never containing another <see cref="ValidationError"/>.
    /// </summary>
    /// <exception cref="ArgumentException">Set to an empty list, including through <c>with</c>.</exception>
    // Normalized on construction and on 'with', so the invariant cannot be bypassed:
    // at least one error, and nested validation errors flattened into field-level errors.
    public IReadOnlyList<Error> Errors { get; init => field = Normalize(value); } = Normalize(Errors);

    /// <summary>Collects the errors of every failed result into one validation error.</summary>
    /// <param name="results">Results to inspect; successful ones are ignored.</param>
    /// <exception cref="ArgumentException">None of <paramref name="results"/> failed.</exception>
    public static ValidationError FromResults(IEnumerable<Result> results) =>
        new([.. results.Where(r => r.IsFailure).SelectMany(r => r.Errors)]);

    /// <summary>
    /// Whether <paramref name="other"/> is a validation error with the same errors in the same order.
    /// </summary>
    /// <param name="other">The validation error to compare with.</param>
    // Records compare collections by reference; validation errors are equal when their errors are.
    public bool Equals(ValidationError? other) =>
        other is not null && base.Equals(other) && Errors.SequenceEqual(other.Errors);

    /// <inheritdoc/>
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