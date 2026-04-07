using Eduriam.Application.Models.Auth;
using Eduriam.Data.Entities;
using FluentValidation;

namespace Eduriam.Application.Validators.Auth;

public class LoginUserModelValidator : AbstractValidator<LoginUserModel>
{
    public LoginUserModelValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(User.EmailMaxLength);

        RuleFor(x => x.Password)
            .NotEmpty()
            .MaximumLength(User.PasswordMaxLength);
    }
}

