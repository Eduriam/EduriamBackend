using Eduriam.Application.Models.Auth;
using FluentValidation;

namespace Eduriam.Application.Validators.Auth;

public class RegistrationConfirmModelValidator : AbstractValidator<RegistrationConfirmModel>
{
    public RegistrationConfirmModelValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0);

        RuleFor(x => x.ConfirmationToken)
            .NotEmpty();
    }
}
