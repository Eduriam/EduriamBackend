using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Repositories;

public class LearningStepRepository(AppDbContenxt _dataContext) : RepositoryBase<LearningStep>(_dataContext), ILearningStepRepository
{
    public async Task AddExercise(int stepId, Exercise exercise)
    {
        var step = await _dataContext.Set<LearningStep>()
            .Include(l => l.Exercises)
            .FirstOrDefaultAsync(e => e.Id == stepId);

        if (step is null || step.Exercises.Contains(exercise))
            throw new InvalidIDException("Learning step does not exist.");
        
        step.Exercises.Add(exercise);
    }
}
