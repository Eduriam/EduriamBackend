using Eduriam.Application.Models.Auth;
using FluentValidation;

namespace Eduriam.Application.Validators.Auth;

public class ResetPasswordModelValidator : AbstractValidator<ResetPasswordModel>
{
    public ResetPasswordModelValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress();
    }
}

