using Eduriam.Data.Entities.Relations;

namespace Eduriam.Data.Entities;

public class Exercise : EntityBase
{
    public int EstimatedTimeMs { get; set; }
    public int? LessonItemId { get; set; }
    public virtual LessonItem? LessonItem { get; set; }
    public virtual List<LearningStep> LearningSteps { get; set; } = new();
    public virtual List<LearningStepExercise> LearningStepExercises { get; set; } = new();
}
