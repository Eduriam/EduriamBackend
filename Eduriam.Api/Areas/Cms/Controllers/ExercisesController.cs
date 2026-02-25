using Eduriam.Api.Areas.Cms.Models;
using Eduriam.Application.Services;
using Eduriam.Data.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Cms.Controllers;

public class ExercisesController(IExerciseService exerciseService) : BaseCmsApiController
{
    [HttpPost("atoms/{atomId}/exercises")]
    public async Task<ActionResult<Exercise>> CreateExercise(int atomId, CreateExerciseModel model)
    {
        var appModel = new Application.Models.Exercises.Inbound.CreateExerciseModel
        {
            EstimatedTimeMs = model.EstimatedTimeMs
        };
        return Ok(await exerciseService.CreateExerciseAsync(appModel, atomId));
    }

    [HttpGet("{exerciseId}")]
    public async Task<ActionResult<Exercise>> GetExercise(int exerciseId)
    {
        return Ok(await exerciseService.GetExerciseByIdAsync(exerciseId));
    }

    [HttpPut("{exerciseId}")]
    public async Task<ActionResult> UpdateExercise(int exerciseId, UpdateExerciseModel model)
    {
        var exercise = new Exercise
        {
            EstimatedTimeMs = model.EstimatedTimeMs
        };
        await exerciseService.UpdateExerciseAsync(exerciseId, exercise);
        return NoContent();
    }

    [HttpDelete("{exerciseId}")]
    public async Task<ActionResult> DeleteExercise(int exerciseId)
    {
        await exerciseService.DeleteExerciseAsync(exerciseId);
        return NoContent();
    }
}
