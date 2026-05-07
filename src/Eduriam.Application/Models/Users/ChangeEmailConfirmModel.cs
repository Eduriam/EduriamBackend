using FluentValidation;
namespace Eduriam.Application.Models.Users;

public class ChangeEmailConfirmModel
{
    public string Token { get; set; } = default!;
    public int UserId { get; set; }
    public string NewEmail { get; set; } = default!;
}

internal sealed class ChangeEmailConfirmModelValidator : AbstractValidator<ChangeEmailConfirmModel>
{
    public ChangeEmailConfirmModelValidator()
    {
        RuleFor(x => x.Token).NotEmpty();

        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .WithMessage("UserId must be a positive number.");

        RuleFor(x => x.NewEmail)
            .NotEmpty()
            .EmailAddress();
    }
}
