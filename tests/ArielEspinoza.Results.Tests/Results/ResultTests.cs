namespace ArielEspinoza.Results.Tests.Results;

public class ResultTests
{
    [Fact]
    public void Success_ShouldCreateSuccessfulResult_WithErrorNone()
    {
        var result = Result.Success();

        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Equal(Error.None, result.Error);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void SuccessGeneric_ShouldReturnValue_WhenAccessed()
    {
        var result = Result.Success(42);

        Assert.True(result.IsSuccess);
        Assert.Equal(42, result.Value);
    }

    [Fact]
    public void FailureGeneric_ShouldThrowInvalidOperationException_WhenAccessingValue()
    {
        var error = Error.NotFound("Item.NotFound", "Record was not found.");
        Result<string> result = error;

        Assert.True(result.IsFailure);
        Assert.Throws<InvalidOperationException>(() => _ = result.Value);
    }

    [Fact]
    public void ImplicitOperators_ShouldConvertValueAndErrorsCorrectly()
    {
        Result<string> successResult = "Hello world";
        Result<string> failureResult = Error.Conflict("Item.Conflict", "Already exists.");
        Result<string> multiErrorResult = new[]
        {
            Error.Validation("Field1", "Error 1"),
            Error.Validation("Field2", "Error 2")
        };

        Assert.True(successResult.IsSuccess);
        Assert.Equal("Hello world", successResult.Value);

        Assert.True(failureResult.IsFailure);
        Assert.Equal(ErrorType.Conflict, failureResult.Error.Type);

        Assert.True(multiErrorResult.IsFailure);
        Assert.IsType<ValidationError>(multiErrorResult.Error);
        Assert.Equal(2, multiErrorResult.Errors.Count);
    }

    [Fact]
    public void Match_ShouldExecuteOnSuccess_WhenResultIsSuccess()
    {
        Result<int> result = 10;

        var output = result.Match(
            onSuccess: val => $"Value: {val}",
            onFailure: _ => "Failure");

        Assert.Equal("Value: 10", output);
    }

    [Fact]
    public void Match_ShouldExecuteOnFailure_WhenResultIsFailure()
    {
        Result<int> result = Error.Unauthorized("Auth.Invalid", "Unauthorized access.");

        var output = result.Match(
            onSuccess: val => $"Value: {val}",
            onFailure: res => $"Error: {res.Error.Code}");

        Assert.Equal("Error: Auth.Invalid", output);
    }
}