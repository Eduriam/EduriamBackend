namespace Eduriam.Application.Options;

public sealed class ClientJwtOptions
{
    public const string CmsApiJwtSection = "CmsApiJwt";
    public const string InternalApiJwtSection = "InternalApiJwt";

    public string Key { get; set; } = default!;
    public string Issuer { get; set; } = default!;
    public string Audience { get; set; } = default!;
    public int TokenExpirationMinutes { get; set; }
}
