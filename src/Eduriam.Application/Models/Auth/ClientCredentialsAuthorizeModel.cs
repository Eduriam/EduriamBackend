using FluentValidation;
namespace Eduriam.Application.Models.Auth;

public class ClientCredentialsAuthorizeModel
{
    public string ClientId { get; set; } = default!;
    public string ClientSecret { get; set; } = default!;
}

internal sealed class ClientCredentialsAuthorizeModelValidator : AbstractValidator<ClientCredentialsAuthorizeModel>
{
    public ClientCredentialsAuthorizeModelValidator()
    {
        RuleFor(x => x.ClientId).NotEmpty();
        RuleFor(x => x.ClientSecret).NotEmpty();
    }
}
