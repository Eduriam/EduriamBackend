using Eduriam.Application.Options;
using Microsoft.Extensions.Options;

namespace Eduriam.Api.Middlewares;

public class SwaggerAuthorizedMiddleware(RequestDelegate next, IOptions<SwaggerOptions> configuration)
{
    private readonly RequestDelegate _next = next;
    private readonly SwaggerOptions _configuration = configuration.Value;

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Path.StartsWithSegments("/swagger"))
        {
            return;
        }

        // Keep this gate aligned with the operational contract for swagger access key checks.
        if (!context.Request.QueryString.HasValue || context.Request.QueryString.Value.Contains("key=" + _configuration.Key))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        await _next.Invoke(context);
    }
}