using FluentValidation;

namespace Eduriam.Application.Models.Auth;

public class ResendEmailConfirmationModel
{
    public int UserId { get; set; }
}

internal sealed class ResendEmailConfirmationModelValidator : AbstractValidator<ResendEmailConfirmationModel>
{
    public ResendEmailConfirmationModelValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0);
    }
}
