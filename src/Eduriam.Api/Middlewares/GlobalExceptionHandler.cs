using Eduriam.Application.Exceptions;
using Eduriam.Application.Errors;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Middlewares;

internal sealed class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, 
        Exception exception, 
        CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Exception occurred: {Message}", exception.Message);

        var (statusCode, title, type) = GetExceptionDetails(exception);

        var problemDetails = new ApplicationProblemDetails
        {
            Status = statusCode,
            Title = title,
            Type = type,
            Detail = GetSafeExceptionMessage(exception),
            Code = GetErrorCode(exception),
            Instance = $"{httpContext.Request.Method} {httpContext.Request.Path}"
        };

        httpContext.Response.StatusCode = statusCode;

        await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            Exception = exception,
            HttpContext = httpContext,
            ProblemDetails = problemDetails
        });

        return true;
    }

    private static (int StatusCode, string Title, string Type) GetExceptionDetails(Exception exception)
        => exception switch
        {
            NotFoundException => (404, "Not Found", "https://httpstatuses.com/404"),
            HandledException => (400, "Bad Request", "https://httpstatuses.com/400"),
            UnauthorizedException => (401, "Unauthorized", "https://httpstatuses.com/401"),
            ForbiddenException => (403, "Forbidden", "https://httpstatuses.com/403"),
            InternalServerErrorException => (500, "Internal Server Error", "https://httpstatuses.com/500"),
            
            // Default
            _ => (500, "Internal Server Error", "https://httpstatuses.com/500")
        };

    private static string GetSafeExceptionMessage(Exception exception)
        => exception switch
        {
            NotFoundException or
            HandledException or
            UnauthorizedException or
            ForbiddenException or
            InternalServerErrorException => exception.Message,

            _ => "An unexpected error occurred. Please try again later."
        };

    private static string GetErrorCode(Exception exception)
        => exception switch
        {
            IHasErrorCode withCode => withCode.Code,
            _ => ErrorCodes.InternalServerError
        };
}
