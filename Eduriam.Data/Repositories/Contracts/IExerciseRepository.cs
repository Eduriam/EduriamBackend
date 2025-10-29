using Eduriam.Data.Entities;

namespace Eduriam.Data.Repositories.Contracts;

public interface IExerciseRepository : IRepositoryBase<Exercise>
{
    void AddExercise(Exercise exercise);
}