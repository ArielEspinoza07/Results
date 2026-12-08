using ArielEspinoza.Results.AspNetCore;

using FluentValidation;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace ArielEspinoza.Results.FluentValidation;

public static class ValidationEndpointExtensions
{
    public static TBuilder WithValidation<TBuilder>(this TBuilder builder)
        where TBuilder : IEndpointConventionBuilder
    {
        builder.AddEndpointFilter(async (invocationContext, next) =>
        {
            var serviceProvider = invocationContext.HttpContext.RequestServices;
            var cancellationToken = invocationContext.HttpContext.RequestAborted;
            List<Error>? allErrors = null;

            foreach (var argument in invocationContext.Arguments)
            {
                if (argument is null)
                    continue;

                var argumentType = argument.GetType();
                if (argumentType.IsPrimitive || argumentType == typeof(string))
                    continue;

                var validatorType = typeof(IValidator<>).MakeGenericType(argumentType);
                if (serviceProvider.GetService(validatorType) is not IValidator validator)
                    continue;

                var validationContext = new ValidationContext<object>(argument);
                var validationResult = await validator.ValidateAsync(validationContext, cancellationToken);

                if (!validationResult.IsValid)
                {
                    allErrors ??= [];
                    allErrors.AddRange(validationResult.Errors
                        .Select(f => Error.Validation(f.PropertyName, f.ErrorMessage)));
                }
            }

            if (allErrors is { Count: > 0 })
                return Result.Failure(allErrors).ToProblemDetails();

            return await next(invocationContext);
        });

        return builder;
    }
}