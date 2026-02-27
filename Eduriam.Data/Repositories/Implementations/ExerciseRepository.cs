using Eduriam.Data.Data;
using Eduriam.Data.Entities;

namespace Eduriam.Data.Repositories.Implementations;

public class ExerciseRepository(AppDbContext dataContext) : RepositoryBase<Exercise>(dataContext), IExerciseRepository
{
    public void AddExercise(Exercise exercise) =>
        _dbContext.Exercises
            .Add(exercise);
}
