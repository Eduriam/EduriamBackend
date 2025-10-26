using Microsoft.AspNetCore.Identity;
using Eduriam.Data.Entities.Relations;

namespace Eduriam.Data.Entities;

public class User : IdentityUser<int>
{
    public string Identifier { get; set; } = default!;
    public string? ProfileImageUrl { get; set; }
    public int Streak { get; set; }
    public DateTime? LastSessionDate { get; set; }
    public int Balance { get; set; }
    public int Xp { get; set; }
    public int Level { get; set; }
    public int? DailyGoalMs { get; set; }
    public bool AccountInitialized { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpirationDate { get; set; }
    public virtual Subscription? Subscription { get; set; }
    public virtual List<User> Following { get; set; } = [];
    public virtual List<User> Followers { get; set; } = [];
    public virtual List<Course> Courses { get; set; } = [];
    public virtual List<UserCourse> UserCourses { get; set; } = [];
    public int? SelectedCourseId { get; set; }
    public virtual Course? SelectedCourse { get; set; }
    public virtual List<Topic> Topics { get; set; } = [];
    public virtual List<UserTopic> UserTopics { get; set; } = [];
    public virtual List<Lesson> Lessons { get; set; } = [];
    public virtual List<UserLesson> UserLessons { get; set; } = [];
    public virtual List<Lesson> LessonsCreated { get; set; } = [];
    public virtual List<LessonItem> LessonItems { get; set; } = [];
    public virtual List<UserLessonItem> UserLessonItems { get; set; } = [];
    public virtual List<LearningStat> LearningStats { get; set; } = [];

}
