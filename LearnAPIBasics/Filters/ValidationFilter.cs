using FluentValidation;
using LearnAPIBasics.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace LearnAPIBasics.Filters;

/// <summary>
/// Action filter for handling validation errors.
/// Automatically validates DTOs using FluentValidation and returns standardized error responses.
/// </summary>
public class ValidationFilter : IAsyncActionFilter
{
    private readonly ILogger<ValidationFilter> _logger;

    public ValidationFilter(ILogger<ValidationFilter> logger)
    {
        _logger = logger;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        // Validate all action parameters that have validators
        foreach (var parameter in context.ActionDescriptor.Parameters)
        {
            var argument = context.ActionArguments[parameter.Name];
            if (argument == null) continue;

            var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());
            var validator = context.HttpContext.RequestServices.GetService(validatorType) as IValidator;

            if (validator != null)
            {
                var validationContext = new ValidationContext<object>(argument);
                var validationResult = await validator.ValidateAsync(validationContext);

                if (!validationResult.IsValid)
                {
                    _logger.LogWarning("Validation failed for {ParameterName}: {Errors}", 
                        parameter.Name, string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));

                    var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                    context.Result = new BadRequestObjectResult(
                        ApiResponse<object>.ErrorResponse("Validation failed", errors));
                    return;
                }
            }
        }

        await next();
    }
}

