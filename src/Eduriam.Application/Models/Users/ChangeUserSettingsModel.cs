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
