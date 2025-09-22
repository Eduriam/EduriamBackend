using Eduriam.Application.Exceptions.Auth;
using Eduriam.Data.Exceptions;
using System.Net;
using System.Text.Json;

namespace Eduriam.Api.Middleware;

public class ErrorHandlingMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await next(httpContext);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(httpContext, ex);
        }
    }

    private async static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var statusCode = exception switch
        {
            SignupErrorException => (int)HttpStatusCode.BadRequest,
            InvalidTokenException => (int)HttpStatusCode.Unauthorized,
            EmailErrorException => (int)HttpStatusCode.InternalServerError,
            InvalidIdException => (int)HttpStatusCode.BadRequest,
            CourseMismatchException => (int)HttpStatusCode.BadRequest,
            UserNotInCourseException => (int)HttpStatusCode.BadRequest,
            LessonItemMismatchException => (int)HttpStatusCode.BadRequest,
            LessonTypeMismatchException => (int)HttpStatusCode.BadRequest,
            AccessDeniedException => (int)HttpStatusCode.Forbidden,
            MyBadException => (int)HttpStatusCode.InternalServerError,
            SubscriptionErrorException => (int)HttpStatusCode.BadRequest,
            _ => (int)HttpStatusCode.InternalServerError
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsync(JsonSerializer.Serialize(new { error = exception.Message }));
    }
}
