using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Repositories;

public class LearningStepRepository(AppDbContenxt _dataContext) : RepositoryBase<LearningStep>(_dataContext), ILearningStepRepository
{
    public async Task AddExerciseAsync(int stepId, Exercise exercise)
    {
        var step = await _dbContext.Set<LearningStep>()
            .Include(l => l.Exercises)
            .FirstOrDefaultAsync(e => e.Id == stepId);

        if (step is null || step.Exercises.Contains(exercise))
            throw new InvalidIdException("Learning step does not exist.");
        
        step.Exercises.Add(exercise);
    }
}
