using FluentValidation;
using Eduriam.Data.Entities;
namespace Eduriam.Application.Models.Auth;

public class RegisterUserModel
{
    public string Email { get; set; } = default!;
    public string UserName { get; set; } = default!;
    public string Password { get; set; } = default!;
}

internal sealed class RegisterUserModelValidator : AbstractValidator<RegisterUserModel>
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
