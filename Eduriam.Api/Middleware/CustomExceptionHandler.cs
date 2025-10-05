using Eduriam.Application.Exceptions.Auth;
using Eduriam.Data.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Middleware;

internal sealed class CustomExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<CustomExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, 
        Exception exception, 
        CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Exception occurred: {Message}", exception.Message);

        var (statusCode, title, type) = GetExceptionDetails(exception);

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Type = type,
            Detail = GetSafeExceptionMessage(exception),
            Instance = $"{httpContext.Request.Method} {httpContext.Request.Path}"
        };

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
            // Authentication & Authorization
            InvalidTokenException => (401, "Authentication Failed", "https://httpstatuses.com/401"),
            AccessDeniedException => (403, "Access Denied", "https://httpstatuses.com/403"),
            
            // Validation & Business Logic
            SignupErrorException => (400, "Registration Error", "https://httpstatuses.com/400"),
            InvalidIdException => (400, "Invalid Resource", "https://httpstatuses.com/400"),
            CourseMismatchException => (400, "Course Mismatch", "https://httpstatuses.com/400"),
            UserNotInCourseException => (400, "User Not Enrolled", "https://httpstatuses.com/400"),
            LessonItemMismatchException => (400, "Lesson Item Mismatch", "https://httpstatuses.com/400"),
            LessonTypeMismatchException => (400, "Lesson Type Mismatch", "https://httpstatuses.com/400"),
            SubscriptionErrorException => (400, "Subscription Error", "https://httpstatuses.com/400"),
            
            // Server Errors
            EmailErrorException => (500, "Email Service Error", "https://httpstatuses.com/500"),
            MyBadException => (500, "Internal Server Error", "https://httpstatuses.com/500"),
            
            // Default
            _ => (500, "Internal Server Error", "https://httpstatuses.com/500")
        };

    private static string GetSafeExceptionMessage(Exception exception)
        => exception switch
        {
            SignupErrorException or
            InvalidTokenException or
            AccessDeniedException or
            InvalidIdException or
            CourseMismatchException or
            UserNotInCourseException or
            LessonItemMismatchException or
            LessonTypeMismatchException or
            SubscriptionErrorException => exception.Message,

            _ => "An unexpected error occurred. Please try again later."
        };
}
