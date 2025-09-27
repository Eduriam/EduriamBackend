using AutoMapper;
using Eduriam.Application.Models.Exercises.Inbound;
using Eduriam.Application.Models.LearningSteps;
using Eduriam.Application.Services.Contracts;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Repositories.Contracts;

namespace Eduriam.Application.Services;

public class ExerciseService(IExerciseRepository exerciseRepository, ILessonItemRepository lessonItemRepository,
    ILearningStepRepository learningStepRepository, AppDbContenxt dbContext, IMapper mapper) : IExerciseService
{
    public async Task<LearningStep> CreateLearningStepAsync(CreateLearningStepModel createLearningStepModel, int lessonItemId)
    {
        var lessonItem = await lessonItemRepository.GetByIdAsync(lessonItemId)
            ?? throw new InvalidIdException("Lesson item does not exist.");

        var learningStep = mapper.Map<LearningStep>(createLearningStepModel);
        learningStepRepository.Add(learningStep);
        learningStep.LessonItem = lessonItem;
        await dbContext.SaveChangesAsync();

        if (createLearningStepModel.ExercisesId is not null)
        {
            foreach (var exerciseId in createLearningStepModel.ExercisesId.Select(exerciseModel => exerciseModel.Id))
            {
                var exercise = await exerciseRepository.GetByIdAsync(exerciseId)
                    ?? throw new InvalidIdException($"Exercise {exerciseId} does not exist.");

                if (exercise.LessonItemId != lessonItemId)
                    throw new LessonItemMismatchException(null);

                await learningStepRepository.AddExerciseAsync(learningStep.Id, exercise);
            }
        }

        await dbContext.SaveChangesAsync();
        return learningStep;
    }

    public async Task<Exercise> CreateExerciseAsync(CreateExerciseModel exerciseModel, int lessonItemId)
    {
        var lessonItem = await lessonItemRepository.GetByIdAsync(lessonItemId)
            ?? throw new InvalidIdException("Lesson item does not exist.");

        var exercise = mapper.Map<CreateExerciseModel, Exercise>(exerciseModel);
        exerciseRepository.AddExercise(exercise);
        exercise.LessonItem = lessonItem;
        await dbContext.SaveChangesAsync();

        return exercise;
    }
}
