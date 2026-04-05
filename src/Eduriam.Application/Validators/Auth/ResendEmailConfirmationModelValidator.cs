using Eduriam.Application.Models.Auth;
using Eduriam.Data.Entities;
using FluentValidation;

namespace Eduriam.Application.Validators.Auth;

public class ResendEmailConfirmationModelValidator : AbstractValidator<ResendEmailConfirmationModel>
{
    public ResendEmailConfirmationModelValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(User.EmailMaxLength);
    }
}
