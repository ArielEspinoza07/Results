using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ArielEspinoza.Results.AspNetCore.Tests;

public class ResultExtensionsTests
{
    [Fact]
    public void ToProblemDetails_ShouldUseTheStandardTitleAndPutTheCodeInAnExtension()
    {
        var error = Error.NotFound("Users.NotFound", "User was not found.");

        var problem = Assert.IsType<ProblemHttpResult>(error.ToProblemDetails()).ProblemDetails;

        Assert.Equal(StatusCodes.Status404NotFound, problem.Status);
        Assert.Equal("Not Found", problem.Title);
        Assert.Equal("User was not found.", problem.Detail);
        Assert.Equal("Users.NotFound", problem.Extensions["code"]);
        Assert.False(problem.Extensions.ContainsKey("errors"));
    }

    [Fact]
    public void ToProblemDetails_ShouldUseTheStandardTitle_ForCustomErrorTypes()
    {
        var rateLimit = new ErrorType("RateLimit", StatusCodes.Status429TooManyRequests);
        Result result = new Error("Api.RateLimit", "You have exceeded the request limit.", rateLimit);

        var problem = Assert.IsType<ProblemHttpResult>(result.ToProblemDetails()).ProblemDetails;

        Assert.Equal(StatusCodes.Status429TooManyRequests, problem.Status);
        Assert.Equal("Too Many Requests", problem.Title);
        Assert.Equal("You have exceeded the request limit.", problem.Detail);
        Assert.Equal("Api.RateLimit", problem.Extensions["code"]);
    }

    [Fact]
    public void ToProblemDetails_ShouldOmitTheTitle_WhenTheStatusCodeHasNoStandardReasonPhrase()
    {
        // 432 is unassigned, so there is no standard reason phrase to use as title.
        var error = new Error("Api.Custom", "A custom client error.", new ErrorType("Custom", 432));

        var problem = Assert.IsType<ProblemHttpResult>(error.ToProblemDetails()).ProblemDetails;

        Assert.Equal(432, problem.Status);
        Assert.Null(problem.Title);
    }

    [Fact]
    public void ToProblemDetails_ShouldReturnValidationProblemDetails_GroupingErrorsByCode()
    {
        Result result = new[]
        {
            Error.Validation("Email", "Email is required."),
            Error.Validation("Email", "Email format is invalid."),
            Error.Validation("Age", "Must be at least 18."),
        };

        var problemResult = Assert.IsType<ProblemHttpResult>(result.ToProblemDetails());

        var problem = Assert.IsType<HttpValidationProblemDetails>(problemResult.ProblemDetails);
        Assert.Equal(StatusCodes.Status400BadRequest, problem.Status);
        Assert.Equal("One or more validation errors occurred.", problem.Title);
        Assert.Null(problem.Detail);
        Assert.Equal("Validation.General", problem.Extensions["code"]);
        Assert.Equal(["Email is required.", "Email format is invalid."], problem.Errors["Email"]);
        Assert.Equal(["Must be at least 18."], problem.Errors["Age"]);
    }

    [Fact]
    public void ToProblemDetails_ShouldThrow_WhenErrorIsNone()
    {
        Assert.Throws<ArgumentException>(() => Error.None.ToProblemDetails());
    }

    [Fact]
    public void ToProblemDetails_ShouldThrowInvalidOperationException_WhenResultIsSuccess()
    {
        var result = Result.Success();

        Assert.Throws<InvalidOperationException>(() => result.ToProblemDetails());
    }
}