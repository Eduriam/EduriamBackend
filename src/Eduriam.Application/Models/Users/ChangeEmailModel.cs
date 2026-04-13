using FluentValidation;
namespace Eduriam.Application.Models.Users;

public class ChangeEmailModel
{
    public string NewEmail { get; set; } = default!;
}

internal sealed class ChangeEmailModelValidator : AbstractValidator<ChangeEmailModel>
{
    public ChangeEmailModelValidator()
    {
        RuleFor(x => x.NewEmail)
            .NotEmpty()
            .EmailAddress();
    }
}
