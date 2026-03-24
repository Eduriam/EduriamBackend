using Eduriam.Application.Models.Users;
using Eduriam.Data.Entities;
using FluentValidation;

namespace Eduriam.Application.Validators.Users;

public class ChangeUserSettingsModelValidator : AbstractValidator<ChangeUserSettingsModel>
{
    public ChangeUserSettingsModelValidator()
    {
        RuleFor(x => x.Username)
            .MaximumLength(User.UserNameMaxLength);

        RuleFor(x => x.Name)
            .MaximumLength(100);

        RuleFor(x => x.DailyGoal)
            .GreaterThanOrEqualTo(0);
    }
}
