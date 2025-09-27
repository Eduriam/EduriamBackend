using Eduriam.Application.Models.Exercises.Inbound;
using Eduriam.Application.Models.LearningSteps;
using Eduriam.Application.Services.Contracts;
using Eduriam.Data.Constants;
using Eduriam.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

public class ExerciseController(IExerciseService exerciseService) : BaseApiController
{
    [HttpPost("learning-steps"), Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult<LearningStep>> CreateLearningStep(CreateLearningStepModel createLearningStepModel, [FromQuery] int lessonItemId)
    {
        return Ok(await exerciseService.CreateLearningStepAsync(createLearningStepModel, lessonItemId));
    }

    [HttpPost("text"), Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult<Exercise>> CreateTextExercise(CreateTextExerciseModel exerciseModel, [FromQuery] int lessonItemId)
    {
        return Ok(await exerciseService.CreateExerciseAsync(exerciseModel, lessonItemId));
    }

    [HttpPost("build-word"), Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult<Exercise>> CreateBuildWordExercise(CreateBuildWordExerciseModel exerciseModel, [FromQuery] int lessonItemId)
    {
        return Ok(await exerciseService.CreateExerciseAsync(exerciseModel, lessonItemId));
    }

    [HttpPost("fill-sentence"), Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult<Exercise>> CreateFillInSentenceExercise(CreateFillInSentenceExerciseModel exerciseModel, [FromQuery] int lessonItemId)
    {
        return Ok(await exerciseService.CreateExerciseAsync(exerciseModel, lessonItemId));
    }

    [HttpPost("fill-table"), Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult<Exercise>> CreateFillInTableExercise(CreateFillInTableExerciseModel exerciseModel, [FromQuery] int lessonItemId)
    {
        return Ok(await exerciseService.CreateExerciseAsync(exerciseModel, lessonItemId));
    }

    [HttpPost("listening"), Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult<Exercise>> CreateListeningExercise(CreateListeningExerciseModel exerciseModel, [FromQuery] int lessonItemId)
    {
        return Ok(await exerciseService.CreateExerciseAsync(exerciseModel, lessonItemId));
    }

    [HttpPost("read-aloud"), Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult<Exercise>> CreateReadAloudExercise(CreateReadAloudExerciseModel exerciseModel, [FromQuery] int lessonItemId)
    {
        return Ok(await exerciseService.CreateExerciseAsync(exerciseModel, lessonItemId));
    }

    [HttpPost("reading"), Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult<Exercise>> CreateReadingExercise(CreateReadingExerciseModel exerciseModel, [FromQuery] int lessonItemId)
    {
        return Ok(await exerciseService.CreateExerciseAsync(exerciseModel, lessonItemId));
    }

    [HttpPost("repeat-audio"), Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult<Exercise>> CreateRepeatAudioExercise(CreateRepeatAudioExerciseModel exerciseModel, [FromQuery] int lessonItemId)
    {
        return Ok(await exerciseService.CreateExerciseAsync(exerciseModel, lessonItemId));
    }

    [HttpPost("short-listening"), Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult<Exercise>> CreateShortListeningExercise(CreateShortListeningExerciseModel exerciseModel, [FromQuery] int lessonItemId)
    {
        return Ok(await exerciseService.CreateExerciseAsync(exerciseModel, lessonItemId));
    }

    [HttpPost("speech"), Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult<Exercise>> CreateSpeechExercise(CreateSpeechExerciseModel exerciseModel, [FromQuery] int lessonItemId) 
    {
        return Ok(await exerciseService.CreateExerciseAsync(exerciseModel, lessonItemId));
    }
}
