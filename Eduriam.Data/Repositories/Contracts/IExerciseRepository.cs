using Eduriam.Data.Entities;

namespace Eduriam.Data.Repositories.Contracts;

public interface IExerciseRepository : IRepositoryBase<Exercise>
{
    void AddExercise(Exercise exercise);
    Task<IEnumerable<Exercise>> GetFromStepAsync(int stepId);
    Task<IEnumerable<Exercise>> GetRandomFromItemAsync(int itemId, int numberOfExercises);
}