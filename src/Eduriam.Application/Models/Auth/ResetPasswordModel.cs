using FluentValidation;
namespace Eduriam.Application.Models.Auth;

public class ResetPasswordModel
{
    public string Email { get; set; } = default!;
}

internal sealed class ResetPasswordModelValidator : AbstractValidator<ResetPasswordModel>
{
    public ResetPasswordModelValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress();
    }
}
