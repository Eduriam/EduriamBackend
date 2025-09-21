using Eduriam.Application.Config;
using Microsoft.Extensions.Options;

namespace Eduriam.Api.Middleware;

public class SwaggerAuthorizedMiddleware
{
    private readonly RequestDelegate _next;
    private readonly SwaggerSettings _configuration;

    public SwaggerAuthorizedMiddleware(RequestDelegate next, IOptions<SwaggerSettings> configuration)
    {
        _next = next;
        _configuration = configuration.Value;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Path.StartsWithSegments("/swagger"))
        {
            return;
        }

        if (!context.Request.QueryString.HasValue || context.Request.QueryString.Value.Contains("key=" + _configuration.Key))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        await _next.Invoke(context);
    }
}