using Eduriam.Application.Models.Exercises;
using Eduriam.Application.Services;
using Eduriam.Data.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Cms.Controllers;

public class ExercisesController(IExerciseService exerciseService) : BaseCmsApiController
{
    [HttpPost]
    public async Task<IActionResult> CreateExercise([FromBody] ExerciseCreateModel model)
    {
        var id = await exerciseService.CreateExerciseAsync(model);
        return Single(id);
    }

    [HttpGet("{exerciseId}")]
    public async Task<IActionResult> GetExercise(int exerciseId)
    {
        return Single(await exerciseService.GetExerciseByIdAsync(exerciseId));
    }

    [HttpGet]
    public async Task<IActionResult> GetExercises([FromQuery] ExerciseFilter filter)
    {
        return Collection(await exerciseService.GetExercisesAsync(filter));
    }

    [HttpPut("{exerciseId}")]
    public async Task<IActionResult> UpdateExercise(int exerciseId, [FromBody] ExerciseUpdateModel model)
    {
        await exerciseService.UpdateExerciseAsync(exerciseId, model);
        return NoContent();
    }

    [HttpDelete("{exerciseId}")]
    public async Task<IActionResult> DeleteExercise(int exerciseId)
    {
        await exerciseService.DeleteExerciseAsync(exerciseId);
        return NoContent();
    }
}
