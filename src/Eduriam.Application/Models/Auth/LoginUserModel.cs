using FluentValidation;
using Eduriam.Data.Entities;
namespace Eduriam.Application.Models.Auth;

public class LoginUserModel
{
    public string Email { get; set; } = default!;
    public string Password { get; set; } = default!;
}

internal sealed class LoginUserModelValidator : AbstractValidator<LoginUserModel>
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
