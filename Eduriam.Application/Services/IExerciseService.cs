using Eduriam.Application.Models.Exercises;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Services;

public interface IExerciseService
{
    Task<Exercise> CreateExerciseAsync(ExerciseCreateModel exerciseModel, int lessonItemId);
    Task<Exercise?> GetExerciseByIdAsync(int exerciseId);
    Task UpdateExerciseAsync(int exerciseId, Exercise updateModel);
    Task DeleteExerciseAsync(int exerciseId);
}
