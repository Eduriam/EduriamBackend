using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Repositories
{

    public class LearningStepRepository : RepositoryBase<LearningStep>, ILearningStepRepository
    {
        public LearningStepRepository(DataContext _dataContext) : base(_dataContext)
        {
        }

        public async Task AddExercise(long stepId, Exercise exercise)
        {
            var step = await dataContext.Set<LearningStep>().Include(l => l.Exercises).FirstOrDefaultAsync(e => e.Id == stepId);
            if (step != null)
            {

                if (!step.Exercises.Contains(exercise))
                {
                    step.Exercises.Add(exercise);
                }


            }
            else throw new InvalidIDException("Learning step does not exist.");
        }



    }


}
