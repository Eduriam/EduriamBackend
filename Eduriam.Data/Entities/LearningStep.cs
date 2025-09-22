using Eduriam.Data.Entities.Relations;

namespace Eduriam.Data.Entities;

public class LearningStep : EntityBase
{
    public int ToInterval { get; set; }
    public int ExercisesInSession { get; set; }
    public virtual List<Exercise> Exercises { get; set; } = [];
    public virtual List<LearningStepExercise> LearningStepExercises { get; set; } = [];
    public int? LessonItemId { get; set; }
    public virtual LessonItem? LessonItem { get; set; }
}
