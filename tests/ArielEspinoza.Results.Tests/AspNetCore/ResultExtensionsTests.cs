using ArielEspinoza.Results.AspNetCore;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ArielEspinoza.Results.Tests.AspNetCore;

public class ResultExtensionsTests
{
    [Fact]
    public void CustomSmartEnum_ShouldMapToCustomHttpStatusCode()
    {
        var rateLimitType = new ErrorType("RateLimit", StatusCodes.Status429TooManyRequests);
        var error = new Error("Api.RateLimit", "Too many requests.", rateLimitType);
        Result result = error;

        var httpResult = result.ToProblemDetails();

        var problemResult = Assert.IsType<ProblemHttpResult>(httpResult);
        Assert.Equal(StatusCodes.Status429TooManyRequests, problemResult.StatusCode);
        Assert.Equal("Api.RateLimit", problemResult.ProblemDetails.Title);
        Assert.Equal("Too many requests.", problemResult.ProblemDetails.Detail);
    }

    [Fact]
    public void ToProblemDetails_ShouldGroupValidationErrors_InExtensions()
    {
        Result result = new[]
        {
            Error.Validation("Email", "Email is required."),
            Error.Validation("Email", "Email format is invalid."),
            Error.Validation("Age", "Must be at least 18.")
        };

        var httpResult = result.ToProblemDetails();

        var problemResult = Assert.IsType<ProblemHttpResult>(httpResult);
        Assert.Equal(StatusCodes.Status400BadRequest, problemResult.StatusCode);
        Assert.True(problemResult.ProblemDetails.Extensions.ContainsKey("errors"));

        var errorsDict = Assert.IsType<Dictionary<string, string[]>>(
            problemResult.ProblemDetails.Extensions["errors"]);

        Assert.Equal(2, errorsDict["Email"].Length);
        Assert.Single(errorsDict["Age"]);
    }

    [Fact]
    public void ToProblemDetails_ShouldThrowInvalidOperationException_WhenResultIsSuccess()
    {
        var result = Result.Success();

        Assert.Throws<InvalidOperationException>(() => result.ToProblemDetails());
    }
}