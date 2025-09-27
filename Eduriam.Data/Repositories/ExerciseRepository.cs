using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Repositories;

public class ExerciseRepository(AppDbContenxt dataContext) : RepositoryBase<Exercise>(dataContext), IExerciseRepository
{
    public void AddExercise(Exercise exercise) =>
        _dbContext.Set<Exercise>()
            .Add(exercise);

    public async Task<IEnumerable<Exercise>> GetFromStepAsync(int stepId)
    {
        var step = await _dbContext.Set<LearningStep>()
            .Include(s => s.Exercises)
            .FirstOrDefaultAsync(s => s.Id == stepId)
                ?? throw new InvalidIdException("Learning step does not exist.");
        
        var exercisesInSession = step.ExercisesInSession;
        var exercises = step.Exercises;
        return exercises.OrderBy(x => Random.Shared.Next())
            .Take(exercisesInSession);
    }

    public async Task<IEnumerable<Exercise>> GetRandomFromItemAsync(int itemId, int numberOfExercises)
    {
        var item = await _dbContext.Set<LessonItem>()
            .Include(l => l.Exercises)
            .FirstOrDefaultAsync(l => l.Id == itemId)
                ?? throw new InvalidIdException("Lesson item does not exist.");

        var exercises = item.Exercises;
        return exercises.OrderBy(x => Random.Shared.Next()).Take(numberOfExercises);
    }
}
