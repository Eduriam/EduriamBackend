using FluentValidation;
namespace Eduriam.Application.Models.Auth;

public class AuthCodeExchangeModel
{
    public string Code { get; set; } = default!;
}

internal sealed class AuthCodeExchangeModelValidator : AbstractValidator<AuthCodeExchangeModel>
{
    public AuthCodeExchangeModelValidator()
    {
        RuleFor(x => x.Code).NotEmpty();
    }
}
