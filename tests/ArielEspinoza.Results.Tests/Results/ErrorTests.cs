namespace ArielEspinoza.Results.Tests.Results;

public class ErrorTests
{
    [Fact]
    public void None_ShouldHaveEmptyCodeAndMessage()
    {
        Assert.Equal(string.Empty, Error.None.Code);
        Assert.Equal(string.Empty, Error.None.Message);
        Assert.Equal(ErrorType.Failure, Error.None.Type);
    }

    [Fact]
    public void FactoryMethods_ShouldCreateErrorsWithExpectedErrorType()
    {
        var failure = Error.Failure("Code.Failure", "Failure message");
        var validation = Error.Validation("Code.Validation", "Validation message");
        var notFound = Error.NotFound("Code.NotFound", "NotFound message");
        var conflict = Error.Conflict("Code.Conflict", "Conflict message");
        var unauthorized = Error.Unauthorized("Code.Unauthorized", "Unauthorized message");
        var forbidden = Error.Forbidden("Code.Forbidden", "Forbidden message");

        Assert.Equal(ErrorType.Failure, failure.Type);
        Assert.Equal(ErrorType.Validation, validation.Type);
        Assert.Equal(ErrorType.NotFound, notFound.Type);
        Assert.Equal(ErrorType.Conflict, conflict.Type);
        Assert.Equal(ErrorType.Unauthorized, unauthorized.Type);
        Assert.Equal(ErrorType.Forbidden, forbidden.Type);
    }

    [Fact]
    public void CustomSmartEnum_ShouldPreserveNameAndHttpStatusCode()
    {
        var customType = new ErrorType("PaymentRequired", 402);
        var error = new Error("Billing.PaymentRequired", "Payment is required.", customType);

        Assert.Equal("PaymentRequired", error.Type.Name);
        Assert.Equal(402, error.Type.StatusCode);
    }

    [Fact]
    public void ValidationErrorFromResults_ShouldAggregateAllErrorsFromFailedResults()
    {
        var successResult = Result.Success();
        var singleFailure = Result.Failure(Error.Validation("Email", "Email is required."));
        var multiFailure = Result.Failure(
        [
            Error.Validation("Password", "Too short."),
            Error.Validation("Password", "Must contain a number.")
        ]);

        var validationError = ValidationError.FromResults([successResult, singleFailure, multiFailure]);

        Assert.Equal(ErrorType.Validation, validationError.Type);
        Assert.Equal(3, validationError.Errors.Count);
        Assert.Contains(validationError.Errors, e => e.Code == "Email");
        Assert.Equal(2, validationError.Errors.Count(e => e.Code == "Password"));
    }
}