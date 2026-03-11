using Microsoft.AspNetCore.Identity;

namespace Eduriam.Data.Entities;

public class User : IdentityUser<int>
{
    public const int UserNameMaxLength = 30;
    public const int EmailMaxLength = 256;
    public const int PasswordMaxLength = 128;
    public const int FirstNameMaxLength = 50;
    public const int LastNameMaxLength = 50;

    public string Identifier { get; set; } = default!;
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string? GoogleId { get; set; }
    public string? ProfileImageUrl { get; set; }
    public int Streak { get; set; }
    public DateTime? LastSessionDate { get; set; }
    public int Balance { get; set; }
    public int Xp { get; set; }
    public int Level { get; set; }
    public int? DailyGoalMs { get; set; }
    public virtual Subscription? Subscription { get; set; }
    public virtual ICollection<User> Following { get; set; } = [];
    public virtual ICollection<User> Followers { get; set; } = [];
    public virtual ICollection<UserCourse> UserCourses { get; set; } = [];
    public virtual ICollection<UserAtomProgress> UserLessonItems { get; set; } = [];
    public virtual ICollection<LearningStatistics> LearningStats { get; set; } = [];
    public virtual ICollection<UserToken> UserTokens { get; set; } = [];
}
