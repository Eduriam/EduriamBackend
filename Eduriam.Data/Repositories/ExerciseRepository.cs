using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Repositories;

public class ExerciseRepository(AppDbContenxt _dataContext) : RepositoryBase<Exercise>(_dataContext), IExerciseRepository
{
    public void AddExercise(Exercise exercise) =>
        _dataContext.Set<Exercise>()
            .Add(exercise);

    public async Task<IEnumerable<Exercise>> GetFromStep(int stepId)
    {
        var step = await _dataContext.Set<LearningStep>()
            .Include(s => s.Exercises)
            .FirstOrDefaultAsync(s => s.Id == stepId)
                ?? throw new InvalidIDException("Learning step does not exist.");
        
        var exercisesInSession = step.ExercisesInSession;
        var exercises = step.Exercises;
        return exercises.OrderBy(x => Random.Shared.Next()).Take(exercisesInSession);
    }

    public async Task<IEnumerable<Exercise>> GetRandomFromItem(int itemId, int numberOfExercises)
    {
        var item = await _dataContext.Set<LessonItem>()
            .Include(l => l.Exercises)
            .FirstOrDefaultAsync(l => l.Id == itemId);
        if (item == null)
            throw new InvalidIDException("Lesson item does not exist.");

        var exercises = item.Exercises;
        return exercises.OrderBy(x => Random.Shared.Next()).Take(numberOfExercises);
    }
}
