using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Repositories.Contracts;

namespace Eduriam.Data.Repositories;

public class ExerciseRepository(AppDbContenxt dataContext) : RepositoryBase<Exercise>(dataContext), IExerciseRepository
{
    public void AddExercise(Exercise exercise) =>
        _dbContext.Set<Exercise>()
            .Add(exercise);
}
