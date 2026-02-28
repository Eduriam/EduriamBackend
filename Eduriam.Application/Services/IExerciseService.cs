using Eduriam.Application.Models.Exercises.Inbound;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Services;

public interface IExerciseService
{
    Task<Exercise> CreateExerciseAsync(CreateExerciseModel exerciseModel, int lessonItemId);
    Task<Exercise?> GetExerciseByIdAsync(int exerciseId);
    Task UpdateExerciseAsync(int exerciseId, Exercise updateModel);
    Task DeleteExerciseAsync(int exerciseId);
}
