using FluentValidation;
namespace Eduriam.Application.Models.Auth;

using Eduriam.Data.Entities;

public class ChangePasswordModel
{
    public string ResetToken { get; set; } = default!;
    public int UserId { get; set; }
    public string Password { get; set; } = default!;
}

internal sealed class ChangePasswordModelValidator : AbstractValidator<ChangePasswordModel>
{
    public ChangePasswordModelValidator()
    {
        RuleFor(x => x.ResetToken).NotEmpty();

        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .WithMessage("UserId must be a positive number.");

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(User.PasswordMaxLength);
    }
}
