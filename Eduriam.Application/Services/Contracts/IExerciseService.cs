using Eduriam.Application.DTO.Exercises.Inbound;
using Eduriam.Application.DTO.LearningSteps;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Services.Contracts
{
    public interface IExerciseService
    {
        Task<LearningStep> CreateLearningStep(CreateLearningStepDTO createLearningStepDTO, long lessonItemId);
        Task<Exercise> CreateExercise(CreateExerciseDTO exerciseDTO, long lessonItemId);
    }
}