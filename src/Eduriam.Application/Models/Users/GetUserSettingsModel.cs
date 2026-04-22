using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Users;

public class GetUserSettingsModel
{
    public string Name { get; set; } = default!;
    public string Username { get; set; } = default!;
    public string? StreakTimeZoneId { get; set; }
    public int? DailyGoal { get; set; }
    public AvatarModel Avatar { get; set; } = new();
    public ProductPreferencesModel? ProductPreferences { get; set; }
    public ThemeMode ThemeMode { get; set; }
    public NotificationPreferencesModel? NotificationPreferences { get; set; }
}
