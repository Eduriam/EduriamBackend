using FluentValidation;
namespace Eduriam.Application.Models.Auth;

public class RefreshTokenModel
{
    public string RefreshToken { get; set; } = default!;
}

internal sealed class RefreshTokenModelValidator : AbstractValidator<RefreshTokenModel>
{
    public RefreshTokenModelValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty();
    }
}
