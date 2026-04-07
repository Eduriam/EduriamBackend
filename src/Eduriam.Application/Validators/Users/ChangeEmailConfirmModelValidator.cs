using Eduriam.Application.Models.Users;
using FluentValidation;

namespace Eduriam.Application.Validators.Users;

public class ChangeEmailConfirmModelValidator : AbstractValidator<ChangeEmailConfirmModel>
{
    public ChangeEmailConfirmModelValidator()
    {
        RuleFor(x => x.Token).NotEmpty();

        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .WithMessage("UserId must be a positive number.");

        RuleFor(x => x.NewEmail)
            .NotEmpty()
            .EmailAddress();
    }
}

