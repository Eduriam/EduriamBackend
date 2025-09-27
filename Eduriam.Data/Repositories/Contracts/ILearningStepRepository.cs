using Eduriam.Data.Entities;

namespace Eduriam.Data.Repositories.Contracts;

public interface ILearningStepRepository : IRepositoryBase<LearningStep>
{
    Task AddExerciseAsync(int stepId, Exercise exercise);
}