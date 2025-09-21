using Eduriam.Application.Models.Exercises.Inbound;
using Eduriam.Application.Models.LearningSteps;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Services.Contracts;

public interface IExerciseService
{
    Task<LearningStep> CreateLearningStep(CreateLearningStepModel createLearningStepModel, int lessonItemId);
    Task<Exercise> CreateExercise(CreateExerciseModel exerciseModel, int lessonItemId);
}