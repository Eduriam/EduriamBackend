using Eduriam.Data.Entities.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Eduriam.Data.Entities;

public class LessonFeedback : EntityBase
{
    public string? Text { get; set; }
    public FeedbackState State { get; set; }
}
