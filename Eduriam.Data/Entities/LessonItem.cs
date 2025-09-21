using Eduriam.Data.Entities.Enums;
using Eduriam.Data.Entities.Relations;

namespace Eduriam.Data.Entities;

public class LessonItem : EntityBase
{
    public LessonType Type { get; set; }
    public virtual List<Lesson> Lessons { get; set; } = new();
    public virtual List<LessonItemLesson> LessonItemLessons { get; set; } = new();
    public virtual List<User> Users { get; set; } = new();
    public virtual List<UserLessonItem> UserLessonItems { get; set; } = new();
    public virtual List<Exercise> Exercises { get; set; } = new();
    public virtual List<LearningStep> LearningSteps { get; set; } = new();
}
