using Eduriam.Data.Entities.Base;
using Eduriam.Data.Enums;

namespace Eduriam.Data.Entities;

public class Preferences : EntityBase
{
    public int UserId { get; set; }
    public virtual User User { get; set; } = default!;

    public ThemeMode ThemeMode { get; set; } = ThemeMode.System;
    public virtual NotificationPreferences? Notifications { get; set; }
    public virtual ProductPreferences? ProductPreferences { get; set; }
}
