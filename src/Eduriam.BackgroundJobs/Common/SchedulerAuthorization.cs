using Microsoft.AspNetCore.Http;

namespace Eduriam.BackgroundJobs.Common;

internal static class SchedulerAuthorization
{
    public static bool IsAuthorized(HttpContext context, string expectedToken, string authHeader)
    {
        if (string.IsNullOrWhiteSpace(expectedToken))
            return false;

        if (!context.Request.Headers.TryGetValue(authHeader, out var sentToken))
            return false;

        return string.Equals(expectedToken, sentToken.ToString(), StringComparison.Ordinal);
    }
}
