using FluentValidation;
using Eduriam.Data.Entities;
namespace Eduriam.Application.Models.Auth;

public class RegisterUserModel
{
    public string Email { get; set; } = default!;
    public string Name { get; set; } = default!;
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

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(User.NameMaxLength);

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(User.PasswordMaxLength);
    }
}
