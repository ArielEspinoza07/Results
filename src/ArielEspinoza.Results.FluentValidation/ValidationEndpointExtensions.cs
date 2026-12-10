using System.Reflection;

using ArielEspinoza.Results.AspNetCore;

using FluentValidation;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace ArielEspinoza.Results.FluentValidation;

/// <summary>
/// Validates Minimal API requests with FluentValidation before the endpoint handler runs.
/// </summary>
public static class ValidationEndpointExtensions
{
    /// <summary>
    /// Validates every handler parameter that has an <see cref="IValidator{T}"/> registered in dependency
    /// injection. If any validation fails, the handler is not called and the response is the problem details
    /// of a <see cref="ValidationError"/> holding every failure (HTTP 400).
    /// </summary>
    /// <remarks>
    /// Apply it to a single endpoint or to a route group. Which parameters are validated is decided once per
    /// endpoint at startup from their declared types; primitives and strings are skipped, and endpoints without
    /// registered validators get no filter at all.
    /// </remarks>
    /// <typeparam name="TBuilder">An endpoint or route group builder.</typeparam>
    /// <param name="builder">The endpoint or route group to validate.</param>
    /// <returns>The same <paramref name="builder"/>, for chaining.</returns>
    public static TBuilder WithValidation<TBuilder>(this TBuilder builder)
        where TBuilder : IEndpointConventionBuilder
    {
        builder.AddEndpointFilterFactory((factoryContext, next) =>
        {
            // Decided once per endpoint at startup, not on every request.
            var validated = ValidatedParameters(factoryContext.MethodInfo, factoryContext.ApplicationServices);

            return validated.Length == 0
                ? next
                : invocationContext => ValidateAsync(invocationContext, validated, next);
        });

        return builder;
    }

    private static (int Index, Type ValidatorType)[] ValidatedParameters(MethodInfo handler, IServiceProvider services)
    {
        var registrations = services.GetService<IServiceProviderIsService>();

        return [.. handler.GetParameters()
            .Select((parameter, index) => (Index: index, parameter.ParameterType))
            .Where(p => !p.ParameterType.IsPrimitive && p.ParameterType != typeof(string))
            .Select(p => (p.Index, ValidatorType: typeof(IValidator<>).MakeGenericType(p.ParameterType)))
            // Without IServiceProviderIsService, keep every candidate and resolve per request.
            .Where(p => registrations?.IsService(p.ValidatorType) ?? true)];
    }

    private static async ValueTask<object?> ValidateAsync(
        EndpointFilterInvocationContext invocationContext,
        (int Index, Type ValidatorType)[] validated,
        EndpointFilterDelegate next)
    {
        var services = invocationContext.HttpContext.RequestServices;
        var cancellationToken = invocationContext.HttpContext.RequestAborted;
        List<Error>? errors = null;

        foreach (var (index, validatorType) in validated)
        {
            if (invocationContext.Arguments[index] is not { } argument
                || services.GetService(validatorType) is not IValidator validator)
                continue;

            var result = await validator.ValidateAsync(new ValidationContext<object>(argument), cancellationToken);

            if (!result.IsValid)
                (errors ??= []).AddRange(result.Errors.Select(f => Error.Validation(f.PropertyName, f.ErrorMessage)));
        }

        return errors is null
            ? await next(invocationContext)
            : Result.Failure(errors).ToProblemDetails();
    }
}