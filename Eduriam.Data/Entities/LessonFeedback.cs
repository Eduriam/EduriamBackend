using Eduriam.Data.Enums;

namespace Eduriam.Data.Entities;

public class LessonFeedback : EntityBase
{
    public string? Text { get; set; }
    public FeedbackState State { get; set; }
    public int UserLessonId { get; set; }
    public virtual UserLesson UserLesson { get; set; } = default!;
}
