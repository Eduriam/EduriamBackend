using System.Security.Cryptography;
using System.Text;
using Eduriam.Application.Options;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace Eduriam.Api.Authorization;

public sealed class InternalAuthorizationHandler(
    IOptions<InternalOptions> options,
    IHttpContextAccessor httpContextAccessor)
    : AuthorizationHandler<InternalAuthorizationRequirement>
{
    private const string BearerPrefix = "Bearer ";

    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context,
        InternalAuthorizationRequirement requirement)
    {
        var httpContext = httpContextAccessor.HttpContext;
        if (httpContext is null)
            return Task.CompletedTask;

        var expected = options.Value.SharedSecret;
        if (string.IsNullOrEmpty(expected))
            return Task.CompletedTask;

        if (httpContext.Request.Headers.TryGetValue(InternalOptions.SharedSecretHeaderName, out var headerValue))
        {
            if (SecretEquals(headerValue.ToString(), expected))
                context.Succeed(requirement);
            return Task.CompletedTask;
        }

        if (httpContext.Request.Headers.TryGetValue("Authorization", out var authValues))
        {
            var auth = authValues.ToString();
            if (auth.StartsWith(BearerPrefix, StringComparison.OrdinalIgnoreCase))
            {
                var token = auth[BearerPrefix.Length..].Trim();
                if (SecretEquals(token, expected))
                    context.Succeed(requirement);
            }
        }

        return Task.CompletedTask;
    }

    private static bool SecretEquals(string provided, string expected)
    {
        var p = Encoding.UTF8.GetBytes(provided);
        var e = Encoding.UTF8.GetBytes(expected);
        if (p.Length != e.Length)
            return false;
        return CryptographicOperations.FixedTimeEquals(p, e);
    }
}
