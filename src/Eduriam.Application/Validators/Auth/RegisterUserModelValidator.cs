using Eduriam.Application.Models.Auth;
using Eduriam.Data.Entities;
using FluentValidation;

namespace Eduriam.Application.Validators.Auth;

public class RegisterUserModelValidator : AbstractValidator<RegisterUserModel>
{
    public RegisterUserModelValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(User.EmailMaxLength);

        RuleFor(x => x.UserName)
            .NotEmpty()
            .MaximumLength(User.UserNameMaxLength);

        RuleFor(x => x.Password)
            .NotEmpty()
            .MaximumLength(User.PasswordMaxLength);
    }
}
