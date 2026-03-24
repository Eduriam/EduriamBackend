using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Users;

public class GetUserSettingsModel
{
    public string Name { get; set; } = default!;
    public string Username { get; set; } = default!;
    public int? DailyGoal { get; set; }
    public AvatarModel? AvatarDefinition { get; set; }
    public CoursePreferencesModel? CoursePreferences { get; set; }
    public ThemeMode ThemeMode { get; set; }
    public NotificationPreferencesModel? NotificationPreferences { get; set; }
}
