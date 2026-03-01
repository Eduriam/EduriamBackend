using Eduriam.Application.Models.Exercises;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Application.Exceptions;
using Microsoft.EntityFrameworkCore;
using Eduriam.Data.Results;
using Eduriam.Data.Extensions;

namespace Eduriam.Application.Services.Implementations;

public class ExerciseService(AppDbContext dbContext) : IExerciseService
{
    public async Task<int> CreateExerciseAsync(ExerciseCreateModel model)
    {
        if (!await dbContext.Atoms.AnyAsync(a => a.Id == model.AtomId))
        {
            throw new NotFoundException("Atom does not exist.");
        }

        var exercise = new Exercise()
        {
            EstimatedTimeMs = model.EstimatedTimeMs,
            AtomId = model.AtomId!.Value,
        };

        dbContext.Exercises.Add(exercise);
        await dbContext.SaveChangesAsync();

        return exercise.Id;
    }

    public async Task<ExerciseModel?> GetExerciseByIdAsync(int exerciseId)
    {
        return await dbContext.Exercises
            .Select(e => new ExerciseModel()
            {
                Id = e.Id,
                EstimatedTimeMs = e.EstimatedTimeMs,
                AtomId = e.AtomId,
            })
            .FirstOrDefaultAsync(e => e.Id == exerciseId);
    }

    public async Task UpdateExerciseAsync(int exerciseId, ExerciseUpdateModel model)
    {
        var exercise = await dbContext.Exercises.FirstOrDefaultAsync(e => e.Id == exerciseId)
            ?? throw new NotFoundException("Exercise does not exist.");

        exercise.EstimatedTimeMs = model.EstimatedTimeMs;

        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteExerciseAsync(int exerciseId)
    {
        var exercise = await dbContext.Exercises.FirstOrDefaultAsync(e => e.Id == exerciseId);

        if (exercise is null)
        {
            return;
        }

        dbContext.Exercises.Remove(exercise);
        await dbContext.SaveChangesAsync();
    }

    public Task<PagedResult<ExerciseModel>> GetExercisesAsync(ExerciseFilter filter)
    {
        var query = dbContext.Exercises.AsQueryable();

        if (filter.AtomId.HasValue)
        {
            query = query.Where(e => e.AtomId == filter.AtomId.Value);
        }

        return query.Select(e => new ExerciseModel()
        {
            Id = e.Id,
            EstimatedTimeMs = e.EstimatedTimeMs,
            AtomId = e.AtomId,
        }).ToPagedResultAsync(filter);
    }
}
