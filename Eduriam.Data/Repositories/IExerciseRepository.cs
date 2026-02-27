using Eduriam.Data.Entities;

namespace Eduriam.Data.Repositories;

public interface IExerciseRepository : IRepositoryBase<Exercise>
{
    void AddExercise(Exercise exercise);
}
