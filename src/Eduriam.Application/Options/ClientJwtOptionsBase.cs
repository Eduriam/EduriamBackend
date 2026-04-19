namespace Eduriam.Application.Options;

public abstract class ClientJwtOptionsBase
{
    public string Key { get; set; } = default!;
    public string Issuer { get; set; } = default!;
    public string Audience { get; set; } = default!;
    public int TokenExpirationMinutes { get; set; }
}
