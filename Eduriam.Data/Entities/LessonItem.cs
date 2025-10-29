using Eduriam.Data.Data;
using Eduriam.Data.Enums;

namespace Eduriam.Data.Entities;

public class LessonItem : EntityBase
{
    public LessonType Type { get; set; }
    public virtual List<Lesson> Lessons { get; set; } = [];
    public virtual List<LessonItemLesson> LessonItemLessons { get; set; } = [];
    public virtual List<User> Users { get; set; } = [];
    public virtual List<UserLessonItem> UserLessonItems { get; set; } = [];
    public virtual List<Exercise> Exercises { get; set; } = [];
}
