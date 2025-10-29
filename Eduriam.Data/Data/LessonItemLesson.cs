using Eduriam.Data.Entities;

namespace Eduriam.Data.Data;

public class LessonItemLesson : EntityBase
{
    public int LessonItemId { get; set; }
    public virtual LessonItem LessonItem { get; set; } = default!;
    public int LessonId { get; set; }
    public virtual Lesson Lesson { get; set; } = default!;
    public int? OrderInLesson { get; set; }
}
