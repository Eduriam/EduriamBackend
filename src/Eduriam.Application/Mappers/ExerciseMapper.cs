using Eduriam.Application.Models.Exercises;
using Eduriam.Data.Entities;
using Riok.Mapperly.Abstractions;

namespace Eduriam.Application.Mappers;

[Mapper]
public partial class ExerciseMapper
{
    public ExerciseModel ToGetExerciseModel(Exercise exercise)
    {
        var model = ToExerciseModel(exercise);
        model.Type = exercise.GetType().Name;
        return model;
    }

    [MapperIgnoreTarget(nameof(ExerciseModel.Type))]
    [MapperIgnoreTarget(nameof(ExerciseModel.LessonItemId))]
    [MapperIgnoreTarget(nameof(ExerciseModel.IsNew))]
    [MapperIgnoreTarget(nameof(ExerciseModel.LessonId))]
    private partial ExerciseModel ToExerciseModel(Exercise exercise);

    public IEnumerable<ExerciseModel> ToExerciseModels(IEnumerable<Exercise> exercises)
    {
        return exercises.Select(ToGetExerciseModel);
    }
}
