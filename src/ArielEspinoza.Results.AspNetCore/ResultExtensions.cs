using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;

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
    /// Converts an error into an RFC 9457 problem details response. <c>status</c> comes from the error type,
    /// <c>title</c> is the standard reason phrase of that status (omitted when it has none), <c>detail</c> is the
    /// message and the error code is in the <c>code</c> extension. A <see cref="ValidationError"/> becomes a
    /// validation problem instead: its <c>errors</c> member groups the messages of its errors by code (usually
    /// the field name), with the standard validation title and no <c>detail</c>.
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

        // RFC 9457: 'title' is a human-readable summary of the problem type; the machine-readable code is an extension.
        var extensions = new Dictionary<string, object?> { [CodeExtension] = error.Code };
        var statusCode = error.Type.StatusCode;

        if (error is ValidationError validationError)
        {
            var errors = validationError.Errors
                .GroupBy(e => e.Code)
                .ToDictionary(g => g.Key, g => g.Select(e => e.Message).ToArray());

            return Microsoft.AspNetCore.Http.Results.ValidationProblem(
                errors,
                statusCode: statusCode,
                extensions: extensions);
        }

        var title = ReasonPhrases.GetReasonPhrase(statusCode);

        return Microsoft.AspNetCore.Http.Results.Problem(
            title: title.Length > 0 ? title : null,
            detail: error.Message,
            statusCode: statusCode,
            extensions: extensions);
    }

    private const string CodeExtension = "code";
}