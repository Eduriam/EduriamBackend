using Eduriam.Application.Models.Auth;
using FluentValidation;

namespace Eduriam.Application.Validators.Auth;

public class ChangePasswordModelValidator : AbstractValidator<ChangePasswordModel>
{
    public ChangePasswordModelValidator()
    {
        RuleFor(x => x.ResetToken).NotEmpty();

        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .WithMessage("UserId must be a positive number.");

        RuleFor(x => x.Password).NotEmpty();
    }
}

