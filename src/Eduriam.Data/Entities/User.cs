using Eduriam.Data.Enums;
using Microsoft.AspNetCore.Identity;

namespace Eduriam.Data.Entities;

public class User : IdentityUser<int>
{
    public const int UserNameMaxLength = 30;
    public const int NameMaxLength = 100;
    public const int EmailMaxLength = 256;
    public const int PasswordMaxLength = 128;
    public const int StreakTimeZoneIdMaxLength = 100;

    public string Name { get; set; } = default!;
    public string? GoogleId { get; set; }
    public string? ProfileImageUrl { get; set; }
    public int Streak { get; set; }
    public decimal Balance { get; set; }
    public int Energy { get; set; }
    public DateTime? EnergyResetAt { get; set; }
    public string? StreakTimeZoneId { get; set; }
    public DateOnly? LastStreakLocalActivityDate { get; set; }
    public LeagueType? CurrentLeague { get; set; }
    public bool AccountInitialized { get; set; }
    public int DailyGoal { get; set; }

    public DateTime? LastFreeTrialOfferAt { get; set; }

    public virtual Preferences? Preferences { get; set; }
    public virtual Avatar? Avatar { get; set; }
    public virtual ICollection<Subscription> Subscriptions { get; set; } = [];
    public virtual ICollection<User> Following { get; set; } = [];
    public virtual ICollection<User> Followers { get; set; } = [];
    public virtual ICollection<UserProduct> UserProducts { get; set; } = [];
    public virtual ICollection<UserAtomProgress> UserLessonItems { get; set; } = [];
    public virtual ICollection<LearningStatistics> LearningStats { get; set; } = [];
    public virtual ICollection<UserToken> UserTokens { get; set; } = [];
    public virtual ICollection<UserAchievement> UserAchievements { get; set; } = [];
    public virtual ICollection<UserShopItem> UserShopItems { get; set; } = [];
    public virtual ICollection<UserNotice> Notices { get; set; } = [];
    public virtual ICollection<TournamentGroupUser> TournamentGroupUsers { get; set; } = [];
    public virtual ICollection<StudySessionStatistics> StudySessionStatistics { get; set; } = [];
    public virtual ICollection<UserDeviceToken> DeviceTokens { get; set; } = [];
    public virtual ICollection<StudyReminderDelivery> StudyReminderDeliveries { get; set; } = [];
}
