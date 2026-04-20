using Eduriam.Data.Entities;
using FluentValidation;

namespace Eduriam.Application.Models.Users;

public class RegisterDeviceTokenModel
{
    public string Token { get; set; } = default!;
}

internal sealed class RegisterDeviceTokenModelValidator : AbstractValidator<RegisterDeviceTokenModel>
{
    public RegisterDeviceTokenModelValidator()
    {
        RuleFor(x => x.Token)
            .NotEmpty()
            .MaximumLength(UserDeviceToken.TokenMaxLength);
    }
}
