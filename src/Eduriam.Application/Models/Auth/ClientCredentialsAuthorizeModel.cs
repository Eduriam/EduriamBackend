namespace Eduriam.Application.Models.Auth;

public class ClientCredentialsAuthorizeModel
{
    public string ClientId { get; set; } = default!;

    public string ClientSecret { get; set; } = default!;
}
