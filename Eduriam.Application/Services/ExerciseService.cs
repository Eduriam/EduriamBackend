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
    public async Task<LearningStep> CreateLearningStep(CreateLearningStepModel createLearningStepModel, int lessonItemId)
    {
        var lessonItem = await lessonItemRepository.GetById(lessonItemId)
            ?? throw new InvalidIdException("Lesson item does not exist.");

        var learningStep = mapper.Map<LearningStep>(createLearningStepModel);
        learningStepRepository.Add(learningStep);
        learningStep.LessonItem = lessonItem;
        await dbContext.SaveChangesAsync();

        foreach (var exerciseModel in createLearningStepModel.ExercisesId)
        {
            var exercise = await exerciseRepository.GetById(exerciseModel.Id)
                ?? throw new InvalidIdException($"Exercise {exerciseModel.Id} does not exist.");

            if (exercise.LessonItemId != lessonItemId)
                throw new LessonItemMismatchException(null);

            await learningStepRepository.AddExercise(learningStep.Id, exercise);
        }

        await dbContext.SaveChangesAsync();
        return learningStep;
    }

    public async Task<Exercise> CreateExercise(CreateExerciseModel exerciseModel, int lessonItemId)
    {
        var lessonItem = await lessonItemRepository.GetById(lessonItemId)
            ?? throw new InvalidIdException("Lesson item does not exist.");

        var exercise = mapper.Map<CreateExerciseModel, Exercise>(exerciseModel);
        exerciseRepository.AddExercise(exercise);
        exercise.LessonItem = lessonItem;
        await dbContext.SaveChangesAsync();

        return exercise;
    }
}
