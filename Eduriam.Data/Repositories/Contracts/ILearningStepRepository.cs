using Eduriam.Data.Entities;

namespace Eduriam.Data.Repositories.Contracts;

public interface ILearningStepRepository : IRepositoryBase<LearningStep>
{
    Task AddExercise(int stepId, Exercise exercise);
}