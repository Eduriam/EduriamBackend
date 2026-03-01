using Eduriam.Application.Models.Exercises;
using Eduriam.Data.Entities;
using Eduriam.Data.Results;

namespace Eduriam.Application.Services;

public interface IExerciseService
{
    Task<int> CreateExerciseAsync(ExerciseCreateModel model);
    Task<ExerciseModel?> GetExerciseByIdAsync(int exerciseId);
    Task UpdateExerciseAsync(int exerciseId, ExerciseUpdateModel model);
    Task DeleteExerciseAsync(int exerciseId);
    Task<PagedResult<ExerciseModel>> GetExercisesAsync(ExerciseFilter filter);
}
