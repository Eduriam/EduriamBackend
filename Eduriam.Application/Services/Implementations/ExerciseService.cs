using AutoMapper;
using Eduriam.Application.Models.Exercises.Inbound;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class ExerciseService(AppDbContext dbContext, IMapper mapper) : IExerciseService
{
    public async Task<Exercise> CreateExerciseAsync(CreateExerciseModel exerciseModel, int lessonItemId)
    {
        var lessonItem = await dbContext.Atoms.FirstOrDefaultAsync(a => a.Id == lessonItemId)
            ?? throw new InvalidIdException("Lesson item does not exist.");

        var exercise = mapper.Map<CreateExerciseModel, Exercise>(exerciseModel);
        dbContext.Exercises.Add(exercise);
        exercise.LessonItem = lessonItem;
        await dbContext.SaveChangesAsync();

        return exercise;
    }

    public async Task<Exercise> GetExerciseByIdAsync(int exerciseId)
    {
        return await dbContext.Exercises.FirstOrDefaultAsync(e => e.Id == exerciseId)
            ?? throw new InvalidIdException("Exercise does not exist.");
    }

    public async Task UpdateExerciseAsync(int exerciseId, Exercise updateModel)
    {
        var exercise = await dbContext.Exercises.FirstOrDefaultAsync(e => e.Id == exerciseId)
            ?? throw new InvalidIdException("Exercise does not exist.");

        exercise.EstimatedTimeMs = updateModel.EstimatedTimeMs;

        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteExerciseAsync(int exerciseId)
    {
        var exercise = await dbContext.Exercises.FirstOrDefaultAsync(e => e.Id == exerciseId)
            ?? throw new InvalidIdException("Exercise does not exist.");

        dbContext.Exercises.Remove(exercise);
        await dbContext.SaveChangesAsync();
    }
}
