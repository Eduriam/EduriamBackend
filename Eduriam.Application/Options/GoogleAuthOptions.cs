namespace Eduriam.Application.Options;

public class GoogleAuthOptions
{
    public const string SectionName = "GoogleAuth";

    public string AuthorizationEndpoint { get; set; } = "https://accounts.google.com/o/oauth2/v2/auth";
    public string TokenEndpoint { get; set; } = "https://oauth2.googleapis.com/token";
    public string OidcDiscoveryUrl { get; set; } = "https://accounts.google.com/.well-known/openid-configuration";
    public string[] ValidIssuers { get; set; } = ["https://accounts.google.com", "accounts.google.com"];

    public string ClientId { get; set; } = default!;
    public string ClientSecret { get; set; } = default!;
    public string RedirectUri { get; set; } = default!;
}
