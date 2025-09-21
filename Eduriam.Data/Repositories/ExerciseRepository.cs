using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Repositories;

public class ExerciseRepository : RepositoryBase<Exercise>, IExerciseRepository
{
    public ExerciseRepository(AppDbContenxt _dataContext) : base(_dataContext)
    {
    }

    public void AddExercise(Exercise exercise)
    {
        dataContext.Set<Exercise>().Add(exercise);
    }

    public async Task<IEnumerable<Exercise>> GetFromStep(int stepId)
    {
        var step = await dataContext.Set<LearningStep>().Include(s => s.Exercises).FirstOrDefaultAsync(s => s.Id == stepId);
        if (step != null)
        {
            var exercisesInSession = step.ExercisesInSession;
            var exercises = step.Exercises;
            var rnd = new Random();
            return exercises.OrderBy(x => rnd.Next()).Take(exercisesInSession);
        }
        else throw new InvalidIDException("Learning step does not exist.");

    }

    public async Task<IEnumerable<Exercise>> GetRandomFromItem(int itemId, int numberOfExercises)
    {
        var item = await dataContext.Set<LessonItem>().Include(l => l.Exercises).FirstOrDefaultAsync(l => l.Id == itemId);
        if (item != null)
        {
            var exercises = item.Exercises;
            var rnd = new Random();
            return exercises.OrderBy(x => rnd.Next()).Take(numberOfExercises);
        }
        else throw new InvalidIDException("Lesson item does not exist.");
    }
}
