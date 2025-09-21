namespace Eduriam.Data.Entities.Relations;

public class UserLesson : EntityBase
{
    public int UserId { get; set; }
    public virtual User User { get; set; } = default!;
    public int LessonId { get; set; }
    public virtual Lesson Lesson { get; set; } = default!;
    public int ItemsDone { get; set; }
    public bool IsLearned { get; set; }
    public bool IsVisible { get; set; } 
    public bool IsFavorite { get; set; }
    public LessonFeedback? Feedback { get; set; }
}
