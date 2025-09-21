namespace Eduriam.Data.Entities.Relations;

public class LearningStepExercise : EntityBase
{
    public int LearningStepId { get; set; }
    public virtual LearningStep LearningStep { get; set; } = default!;
    public int ExerciseId { get; set; }
    public virtual Exercise Exercise { get; set; } = default!;
}
