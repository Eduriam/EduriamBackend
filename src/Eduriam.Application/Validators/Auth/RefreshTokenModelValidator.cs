using Eduriam.Application.Models.Auth;
using FluentValidation;

namespace Eduriam.Application.Validators.Auth;

public class RefreshTokenModelValidator : AbstractValidator<RefreshTokenModel>
{
    public RefreshTokenModelValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty();
    }
}

