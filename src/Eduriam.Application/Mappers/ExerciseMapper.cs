using Eduriam.Application.Models.Exercises;
using Eduriam.Data.Entities;
using Riok.Mapperly.Abstractions;

namespace Eduriam.Application.Mappers;

[Mapper]
public partial class ExerciseMapper
{
    public GetExerciseModel ToGetExerciseModel(Exercise exercise)
    {
        var model = MapToGetExerciseModel(exercise);
        model.Type = exercise.GetType().Name;
        return model;
    }

    [MapperIgnoreTarget(nameof(GetExerciseModel.Type))]
    [MapperIgnoreTarget(nameof(GetExerciseModel.LessonItemId))]
    [MapperIgnoreTarget(nameof(GetExerciseModel.IsNew))]
    [MapperIgnoreTarget(nameof(GetExerciseModel.LessonId))]
    private partial GetExerciseModel MapToGetExerciseModel(Exercise exercise);

    public IEnumerable<GetExerciseModel> ToGetExerciseModels(IEnumerable<Exercise> exercises)
    {
        return exercises.Select(ToGetExerciseModel);
    }
}
