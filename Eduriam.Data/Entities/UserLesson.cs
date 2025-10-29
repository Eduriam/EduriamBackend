namespace Eduriam.Data.Entities;

public class UserLesson : EntityBase
{
    public int UserId { get; set; }
    public virtual User User { get; set; } = default!;
    public int LessonId { get; set; }
    public virtual Lesson Lesson { get; set; } = default!;
    public bool IsCompleted { get; set; }
    public virtual LessonFeedback? Feedback { get; set; }
}
