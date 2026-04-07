using Eduriam.Application.Models.Auth;
using FluentValidation;

namespace Eduriam.Application.Validators.Auth;

public class AuthCodeExchangeModelValidator : AbstractValidator<AuthCodeExchangeModel>
{
    public AuthCodeExchangeModelValidator()
    {
        RuleFor(x => x.Code).NotEmpty();
    }
}

