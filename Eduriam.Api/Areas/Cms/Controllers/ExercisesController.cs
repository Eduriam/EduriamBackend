using Eduriam.Application.Models.Exercises;
using Eduriam.Application.Services;
using Eduriam.Data.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Cms.Controllers;

public class ExercisesController(IExerciseService exerciseService) : BaseCmsApiController
{
    [HttpPost("atoms/{atomId}/exercises")]
    public async Task<IActionResult> CreateExercise(int atomId, ExerciseCreateModel model)
    {
        var appModel = new ExerciseCreateModel
        {
            EstimatedTimeMs = model.EstimatedTimeMs
        };
        return Ok(await exerciseService.CreateExerciseAsync(appModel, atomId));
    }

    [HttpGet("{exerciseId}")]
    public async Task<IActionResult> GetExercise(int exerciseId)
    {
        return Ok(await exerciseService.GetExerciseByIdAsync(exerciseId));
    }

    [HttpPut("{exerciseId}")]
    public async Task<IActionResult> UpdateExercise(int exerciseId, ExerciseUpdateModel model)
    {
        var exercise = new Exercise
        {
            EstimatedTimeMs = model.EstimatedTimeMs
        };
        await exerciseService.UpdateExerciseAsync(exerciseId, exercise);
        return NoContent();
    }

    [HttpDelete("{exerciseId}")]
    public async Task<IActionResult> DeleteExercise(int exerciseId)
    {
        await exerciseService.DeleteExerciseAsync(exerciseId);
        return NoContent();
    }
}
