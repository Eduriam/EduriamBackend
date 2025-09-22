using Eduriam.Data.Entities.Enums;

namespace Eduriam.Data.Entities;

public class LessonFeedback : EntityBase
{
    public string? Text { get; set; }
    public FeedbackState State { get; set; }
}
