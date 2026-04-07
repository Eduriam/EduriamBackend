using Eduriam.Application.Models.Users;
using FluentValidation;

namespace Eduriam.Application.Validators.Users;

public class ChangeEmailModelValidator : AbstractValidator<ChangeEmailModel>
{
    public ChangeEmailModelValidator()
    {
        RuleFor(x => x.NewEmail)
            .NotEmpty()
            .EmailAddress();
    }
}

