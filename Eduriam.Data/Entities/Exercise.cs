namespace Eduriam.Data.Entities;

public class Exercise : EntityBase
{
    public int EstimatedTimeMs { get; set; }
    public int? LessonItemId { get; set; }
    public virtual LessonItem? LessonItem { get; set; }
}
