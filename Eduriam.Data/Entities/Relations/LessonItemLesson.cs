namespace Eduriam.Data.Entities.Relations;

public class LessonItemLesson : EntityBase
{
    public int LessonItemId { get; set; }
    public virtual LessonItem LessonItem { get; set; } = default!;
    public int LessonId { get; set; }
    public virtual Lesson Lesson { get; set; } = default!;
    public double? OrderInLesson { get; set; }
}
