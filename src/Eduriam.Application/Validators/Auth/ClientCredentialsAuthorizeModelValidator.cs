using Eduriam.Application.Models.Auth;
using FluentValidation;

namespace Eduriam.Application.Validators.Auth;

public class ClientCredentialsAuthorizeModelValidator : AbstractValidator<ClientCredentialsAuthorizeModel>
{
    public ClientCredentialsAuthorizeModelValidator()
    {
        RuleFor(x => x.ClientId).NotEmpty();
        RuleFor(x => x.ClientSecret).NotEmpty();
    }
}

