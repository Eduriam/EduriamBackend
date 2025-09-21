using Microsoft.AspNetCore.Identity;
using Eduriam.Data.Entities.Relations;

namespace Eduriam.Data.Entities;

public class User : IdentityUser<int>
{
    public string? Name { get; set; }
    public string? ProfileImageUrl { get; set; }
    public int Streak { get; set; }
    public DateTime? LastSessionDate { get; set; }
    public int? Balance { get; set; }
    public int Xp { get; set; }
    public int Level { get; set; }
    public int? DailyGoalMs { get; set; }
    public bool AccountInitialized { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpirationDate { get; set; }
    public virtual Subscription? Subscription { get; set; }
    public virtual List<User> Following { get; set; } = new();
    public virtual List<User> Followers { get; set; } = new();
    public virtual List<Course> Courses { get; set; } = new();
    public virtual List<UserCourse> UserCourses { get; set; } = new();
    public int? SelectedCourseId { get; set; }
    public virtual Course? SelectedCourse { get; set; }
    public virtual List<Topic> Topics { get; set; } = new();
    public virtual List<UserTopic> UserTopics { get; set; } = new();
    public virtual List<Lesson> Lessons { get; set; } = new();
    public virtual List<UserLesson> UserLessons { get; set; } = new();
    public virtual List<Lesson> LessonsCreated { get; set; } = new();
    public virtual List<LessonItem> LessonItems { get; set; } = new();
    public virtual List<UserLessonItem> UserLessonItems { get; set; } = new();
    public virtual List<LearningStat> LearningStats { get; set; } = new();

}
