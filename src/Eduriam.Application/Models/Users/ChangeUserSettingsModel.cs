using FluentValidation;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Users;

public class ChangeUserSettingsModel
{
    public string? Name { get; set; }
    public string? Username { get; set; }
    public string? StreakTimeZoneId { get; set; }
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
            .MaximumLength(User.UserNameMaxLength)
            .Must(u => string.IsNullOrEmpty(u) || u.All(c => char.IsAsciiLetterOrDigit(c)))
            .WithMessage("Username may only contain letters and digits.");

        RuleFor(x => x.Name)
            .MaximumLength(User.NameMaxLength);

        RuleFor(x => x.DailyGoal)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.StreakTimeZoneId)
            .Must(tz => string.IsNullOrWhiteSpace(tz) || IsValidIanaTimeZone(tz))
            .WithMessage("Invalid streak time zone id.");
    }

    private static bool IsValidIanaTimeZone(string tz)
    {
        try
        {
            _ = TimeZoneInfo.FindSystemTimeZoneById(tz.Trim());
            return true;
        }
        catch (TimeZoneNotFoundException)
        {
            return false;
        }
        catch (InvalidTimeZoneException)
        {
            return false;
        }
    }
}
