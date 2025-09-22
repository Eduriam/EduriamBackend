using Eduriam.Data.Entities.Enums;

namespace Eduriam.Application.Models.Lessons;

public class LessonFeedbackModel
{
    public string? Text { get; set; }
    public FeedbackState? State { get; set; }
}