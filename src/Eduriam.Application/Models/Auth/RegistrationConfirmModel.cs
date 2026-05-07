using FluentValidation;
namespace Eduriam.Application.Models.Auth;

public class RegistrationConfirmModel
{
    public int UserId { get; set; }
    public string ConfirmationToken { get; set; } = default!;
}

internal sealed class RegistrationConfirmModelValidator : AbstractValidator<RegistrationConfirmModel>
{
    public RegistrationConfirmModelValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0);

        RuleFor(x => x.ConfirmationToken)
            .NotEmpty();
    }
}
