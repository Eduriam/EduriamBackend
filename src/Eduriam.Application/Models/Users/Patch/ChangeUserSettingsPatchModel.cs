using Eduriam.Application.Models.Common;
using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Users.Patch;

public class ChangeUserSettingsPatchModel
{
    public Optional<string?> Name { get; set; }
    public Optional<string?> Username { get; set; }
    public Optional<int?> DailyGoal { get; set; }
    public Optional<UpdateAvatarPatchModel?> Avatar { get; set; }
    public Optional<ProductPreferencesPatchModel?> ProductPreferences { get; set; }
    public Optional<ThemeMode?> Theme { get; set; }
    public Optional<NotificationPreferencesPatchModel?> NotificationPreferences { get; set; }
    public Optional<string?> StreakTimeZoneId { get; set; }
}

