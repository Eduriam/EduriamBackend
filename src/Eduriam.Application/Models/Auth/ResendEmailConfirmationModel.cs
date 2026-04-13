using FluentValidation;
using Eduriam.Data.Entities;
namespace Eduriam.Application.Models.Auth;

public class ResendEmailConfirmationModel
{
    public string Email { get; set; } = default!;
}

internal sealed class ResendEmailConfirmationModelValidator : AbstractValidator<ResendEmailConfirmationModel>
{
    public ResendEmailConfirmationModelValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(User.EmailMaxLength);
    }
}
