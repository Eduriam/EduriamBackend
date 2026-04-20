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
            .MaximumLength(User.UserNameMaxLength);

        RuleFor(x => x.Name)
            .MaximumLength(User.NameMaxLength);

        RuleFor(x => x.DailyGoal)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.StreakTimeZoneId)
            .Must(tz => string.IsNullOrWhiteSpace(tz) || IsValidIanaTimeZone(tz))
            .WithMessage("Invalid streak time zone id.");

        RuleFor(x => x.NotificationPreferences!.StudyReminderMinutesBefore)
            .GreaterThanOrEqualTo(0)
            .When(x => x.NotificationPreferences?.StudyReminderMinutesBefore.HasValue == true);

        RuleFor(x => x.NotificationPreferences!.StudyReminderMinutesBefore)
            .LessThanOrEqualTo(NotificationPreferences.MaxStudyReminderMinutesBefore)
            .When(x => x.NotificationPreferences?.StudyReminderMinutesBefore.HasValue == true);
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
