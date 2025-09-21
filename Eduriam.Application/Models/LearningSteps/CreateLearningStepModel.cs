using AutoMapper;
using AutoMapper.Configuration.Annotations;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.LearningSteps;

[AutoMap(typeof(LearningStep), ReverseMap = true)]
public class CreateLearningStepModel
{
    public int ToInterval { get; set; }
    public int ExercisesInSession { get; set; }
    [Ignore]
    public List<BaseModel>? ExercisesId { get; set; }
}