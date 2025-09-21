using Eduriam.Data.Entities;

namespace Eduriam.Data.Repositories.Contracts;

public interface IExerciseRepository : IRepositoryBase<Exercise>
{
    void AddExercise(Exercise exercise);
    Task<IEnumerable<Exercise>> GetFromStep(int stepId);
    Task<IEnumerable<Exercise>> GetRandomFromItem(int itemId, int numberOfExercises);
}