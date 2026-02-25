using AutoMapper;
using Eduriam.Application.Models.Exercises.Inbound;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Repositories.Contracts;

namespace Eduriam.Application.Services.Implementations;

public class ExerciseService(IExerciseRepository exerciseRepository, ILessonItemRepository lessonItemRepository, AppDbContext dbContext,
    IMapper mapper) : IExerciseService
{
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

    public async Task<Exercise> GetExerciseByIdAsync(int exerciseId)
    {
        return await exerciseRepository.GetByIdAsync(exerciseId)
            ?? throw new InvalidIdException("Exercise does not exist.");
    }

    public async Task UpdateExerciseAsync(int exerciseId, Exercise updateModel)
    {
        var exercise = await exerciseRepository.GetByIdAsync(exerciseId)
            ?? throw new InvalidIdException("Exercise does not exist.");

        exercise.EstimatedTimeMs = updateModel.EstimatedTimeMs;

        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteExerciseAsync(int exerciseId)
    {
        var exercise = await exerciseRepository.GetByIdAsync(exerciseId)
            ?? throw new InvalidIdException("Exercise does not exist.");

        exerciseRepository.Remove(exercise);
        await dbContext.SaveChangesAsync();
    }
}
