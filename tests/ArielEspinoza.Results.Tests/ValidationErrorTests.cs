namespace ArielEspinoza.Results.Tests;

public class ValidationErrorTests
{
    [Fact]
    public void Constructor_ShouldThrow_WhenThereAreNoErrors()
    {
        Assert.Throws<ArgumentException>(() => new ValidationError([]));
    }

    [Fact]
    public void With_ShouldThrow_WhenReplacingErrorsWithAnEmptyList()
    {
        var error = new ValidationError([Error.Validation("Email", "Email is required.")]);

        Assert.Throws<ArgumentException>(() => error with { Errors = [] });
    }

    [Fact]
    public void FromResults_ShouldThrow_WhenNoResultFailed()
    {
        Assert.Throws<ArgumentException>(() => ValidationError.FromResults([Result.Success(), Result.Success()]));
    }

    [Fact]
    public void Constructor_ShouldFlattenNestedValidationErrors()
    {
        var nested = new ValidationError([Error.Validation("Email", "Email is required.")]);

        var error = new ValidationError([nested, Error.Validation("Age", "Must be at least 18.")]);

        Assert.Equal(["Email", "Age"], error.Errors.Select(e => e.Code));
        Assert.DoesNotContain(error.Errors, e => e is ValidationError);
    }

    [Fact]
    public void Equals_ShouldBeTrue_WhenErrorsAreEqual()
    {
        var first = new ValidationError([Error.Validation("Email", "Email is required.")]);
        var second = new ValidationError([Error.Validation("Email", "Email is required.")]);

        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void Equals_ShouldBeFalse_WhenErrorsDiffer()
    {
        var first = new ValidationError([Error.Validation("Email", "Email is required.")]);
        var second = new ValidationError([Error.Validation("Email", "Email format is invalid.")]);

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Deconstruct_ShouldExposeTheErrors()
    {
        new ValidationError([Error.Validation("Email", "Email is required.")]).Deconstruct(out var errors);

        Assert.Single(errors);
    }
}