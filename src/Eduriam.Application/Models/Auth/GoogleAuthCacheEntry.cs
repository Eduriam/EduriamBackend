namespace Eduriam.Application.Models.Auth;

internal sealed class GoogleAuthCacheEntry
{
    public string CodeVerifier { get; set; } = default!;
}

