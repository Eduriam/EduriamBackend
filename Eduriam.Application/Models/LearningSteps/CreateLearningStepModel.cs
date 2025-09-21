using AutoMapper.Configuration.Annotations;

namespace Eduriam.Application.Models.LearningSteps;

public class CreateLearningStepModel
{
    public int ToInterval { get; set; }
    public int ExercisesInSession { get; set; }
    public List<BaseModel>? ExercisesId { get; set; }
}