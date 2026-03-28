namespace Eduriam.Application.Options;

public class CmsApiOptions
{
    public const string SectionName = "CmsApiJwt";

    public string Key { get; set; } = default!;
    public string Issuer { get; set; } = default!;
    public string Audience { get; set; } = default!;
    public int TokenExpirationMinutes { get; set; }
}
