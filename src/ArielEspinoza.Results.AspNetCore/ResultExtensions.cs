using Microsoft.AspNetCore.Http;

namespace ArielEspinoza.Results.AspNetCore;

/// <summary>
/// Maps failed results and errors to RFC 9457 problem details responses for Minimal APIs.
/// </summary>
public static class ResultExtensions
{
    /// <summary>Converts a failed result into a problem details response for its error.</summary>
    /// <param name="result">A failed result.</param>
    /// <returns>The response built by <see cref="ToProblemDetails(Error)"/> for <see cref="Result.Error"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="result"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException"><paramref name="result"/> is a success.</exception>
    public static IResult ToProblemDetails(this Result result)
    {
        ArgumentNullException.ThrowIfNull(result);

        if (result.IsSuccess)
            throw new InvalidOperationException("Cannot convert a successful result to a problem details.");

        return result.Error.ToProblemDetails();
    }

    /// <summary>
    /// Converts an error into a problem details response: <c>status</c> comes from the error type, <c>title</c>
    /// from the code and <c>detail</c> from the message. A <see cref="ValidationError"/> also adds an
    /// <c>errors</c> extension that groups the messages of its errors by code (usually the field name).
    /// </summary>
    /// <param name="error">The error to describe.</param>
    /// <returns>A problem details response.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="error"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="error"/> is <see cref="Error.None"/>.</exception>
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