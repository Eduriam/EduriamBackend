using Eduriam.Application.Exceptions;
using Eduriam.Application.Errors;
using Microsoft.AspNetCore.Diagnostics;

namespace Eduriam.Api.Middlewares;

internal sealed class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger,
    IHostEnvironment hostEnvironment) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title, type) = GetExceptionDetails(exception);
        var errorCode = GetErrorCode(exception);

        using (logger.BeginScope(new Dictionary<string, object?>
        {
            ["ErrorCode"] = errorCode,
            ["HttpStatus"] = statusCode,
            ["ExceptionType"] = exception.GetType().FullName ?? exception.GetType().Name,
            ["RequestPath"] = httpContext.Request.Path.Value ?? string.Empty,
            ["RequestMethod"] = httpContext.Request.Method
        }))
        {
            if (hostEnvironment.IsProduction())
            {
                logger.LogError(exception,
                    "Unhandled exception: {ExceptionType} Code={ErrorCode} Path={Path}",
                    exception.GetType().Name,
                    errorCode,
                    httpContext.Request.Path);
            }
            else
            {
                logger.LogError(exception,
                    "Unhandled exception: {ExceptionType} Code={ErrorCode} Path={Path} Message={Message}",
                    exception.GetType().Name,
                    errorCode,
                    httpContext.Request.Path,
                    exception.Message);
            }
        }

        var problemDetails = new ApplicationProblemDetails
        {
            Status = statusCode,
            Title = title,
            Type = type,
            Detail = GetSafeExceptionMessage(exception),
            Code = errorCode,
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

    private string GetSafeExceptionMessage(Exception exception)
    {
        if (!hostEnvironment.IsProduction())
            return exception.Message;

        // In production we keep messages for expected domain errors, but hide details for unexpected exceptions.
        return exception switch
        {
            NotFoundException or
            HandledException or
            UnauthorizedException or
            ForbiddenException or
            InternalServerErrorException => exception.Message,

            _ => "An unexpected error occurred. Please try again later."
        };
    }

    private static string GetErrorCode(Exception exception)
        => exception switch
        {
            IHasErrorCode withCode => withCode.Code,
            _ => ErrorCodes.Common.InternalServerError
        };
}
