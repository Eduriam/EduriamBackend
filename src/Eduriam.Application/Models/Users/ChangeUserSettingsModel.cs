using FluentValidation;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Users;

public class ChangeUserSettingsModel
{
    public string? Name { get; set; }
    public string? Username { get; set; }
    public int? DailyGoal { get; set; }
    public UpdateAvatarModel? Avatar { get; set; }
    public ProductPreferencesModel? ProductPreferences { get; set; }
    public ThemeMode? Theme { get; set; }
    public NotificationPreferencesModel? NotificationPreferences { get; set; }
}

internal sealed class ChangeUserSettingsModelValidator : AbstractValidator<ChangeUserSettingsModel>
{
    public ChangeUserSettingsModelValidator()
    {
        RuleFor(x => x.Username)
            .MaximumLength(User.UserNameMaxLength);

        RuleFor(x => x.Name)
            .MaximumLength(User.NameMaxLength);

        RuleFor(x => x.DailyGoal)
            .GreaterThanOrEqualTo(0);
    }
}
