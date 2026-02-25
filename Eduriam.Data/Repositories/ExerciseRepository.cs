using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Repositories.Contracts;

namespace Eduriam.Data.Repositories;

public class ExerciseRepository(AppDbContext dataContext) : RepositoryBase<Exercise>(dataContext), IExerciseRepository
{
    public void AddExercise(Exercise exercise) =>
        _dbContext.Exercises
            .Add(exercise);
}
