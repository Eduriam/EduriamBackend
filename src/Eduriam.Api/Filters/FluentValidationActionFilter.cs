using Eduriam.Application.Exceptions;
using Eduriam.Application.Errors;
using FluentValidation;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Eduriam.Api.Filters;

internal sealed class FluentValidationActionFilter(IServiceProvider serviceProvider) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        foreach (var argument in context.ActionArguments.Values)
        {
            if (argument is null || ShouldSkip(argument))
                continue;

            var type = argument.GetType();
            var validatorType = typeof(IValidator<>).MakeGenericType(type);
            if (serviceProvider.GetService(validatorType) is not IValidator validator)
                continue;

            var validationContext = new ValidationContext<object>(argument);
            var result = await validator.ValidateAsync(validationContext, context.HttpContext.RequestAborted);

            if (!result.IsValid)
            {
                // We intentionally avoid returning field-level validator messages and expose only a stable error code.
                var message = string.Join("; ", result.Errors.Select(e => e.ErrorMessage));
                throw new HandledException(ErrorCodes.Common.ValidationFailed);
            }
        }

        await next();
    }

    private static bool ShouldSkip(object argument)
    {
        var type = argument.GetType();
        if (type.IsPrimitive || type == typeof(string) || type.IsEnum)
            return true;

        if (argument is CancellationToken)
            return true;

        return false;
    }
}
