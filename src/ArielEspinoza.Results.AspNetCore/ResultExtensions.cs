using Microsoft.AspNetCore.Http;

namespace ArielEspinoza.Results.AspNetCore;

public static class ResultExtensions
{
    public static IResult ToProblemDetails(this Result result)
    {
        if (result.IsSuccess)
            throw new InvalidOperationException("Cannot convert a successful result to a problem details.");

        return result.Error.ToProblemDetails();
    }

    public static IResult ToProblemDetails(this Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        if (error == Error.None)
            throw new ArgumentException("Error.None does not describe a problem.", nameof(error));

        Dictionary<string, object?>? extensions = null;

        if (error is ValidationError validationError)
        {
            var errorDictionary = validationError.Errors
                .GroupBy(e => e.Code)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.Message).ToArray());

            extensions = new Dictionary<string, object?>
            {
                ["errors"] = errorDictionary
            };
        }

        return Microsoft.AspNetCore.Http.Results.Problem(
            title: error.Code,
            detail: error.Message,
            statusCode: error.Type.StatusCode,
            extensions: extensions);
    }
}