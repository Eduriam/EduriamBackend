using Eduriam.Application.Models.Exercises.Inbound;
using Eduriam.Application.Models.LearningSteps;
using Eduriam.Application.Services.Contracts;
using Eduriam.Data.Constants;
using Eduriam.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

[ApiController]
public class ExerciseController : ControllerBase
{
    private readonly IExerciseService _exerciseService;

    public ExerciseController(IExerciseService exerciseService)
    {
        _exerciseService = exerciseService;
    }

    [HttpPost, Authorize(Roles = RoleNames.Admin)]
    [Route("lesson-items/{lessonItemId}/learning-step")]
    public async Task<ActionResult<LearningStep>> CreateLearningStep(CreateLearningStepModel createLearningStepModel, int lessonItemId)
    {
        return Ok(await _exerciseService.CreateLearningStep(createLearningStepModel, lessonItemId));
    }

    [HttpPost, Authorize(Roles = RoleNames.Admin)]
    [Route("lesson-items/{lessonItemId}/text-exercises")]
    public async Task<ActionResult<Exercise>> CreateTextExercise(CreateTextExerciseModel exerciseModel, int lessonItemId)
    {
        return Ok(await _exerciseService.CreateExercise(exerciseModel, lessonItemId));
    }

    [HttpPost, Authorize(Roles = RoleNames.Admin)]
    [Route("lesson-items/{lessonItemId}/build-word-exercises")]
    public async Task<ActionResult<Exercise>> CreateBuildWordExercise(CreateBuildWordExerciseModel exerciseModel, int lessonItemId)
    {
        return Ok(await _exerciseService.CreateExercise(exerciseModel, lessonItemId));
    }

    [HttpPost, Authorize(Roles = RoleNames.Admin)]
    [Route("lesson-items/{lessonItemId}/fill-sentence-exercises")]
    public async Task<ActionResult<Exercise>> CreateFillInSentenceExercise(CreateFillInSentenceExerciseModel exerciseModel, int lessonItemId)
    {
        return Ok(await _exerciseService.CreateExercise(exerciseModel, lessonItemId));
    }

    [HttpPost, Authorize(Roles = RoleNames.Admin)]
    [Route("lesson-items/{lessonItemId}/fill-table-exercises")]
    public async Task<ActionResult<Exercise>> CreateFillInTableExercise(CreateFillInTableExerciseModel exerciseModel, int lessonItemId)
    {
        return Ok(await _exerciseService.CreateExercise(exerciseModel, lessonItemId));
    }

    [HttpPost, Authorize(Roles = RoleNames.Admin)]
    [Route("lesson-items/{lessonItemId}/listening-exercises")]
    public async Task<ActionResult<Exercise>> CreateListeningExercise(CreateListeningExerciseModel exerciseModel, int lessonItemId)
    {
        return Ok(await _exerciseService.CreateExercise(exerciseModel, lessonItemId));
    }

    [HttpPost, Authorize(Roles = RoleNames.Admin)]
    [Route("lesson-items/{lessonItemId}/read-aloud-exercises")]
    public async Task<ActionResult<Exercise>> CreateReadAloudExercise(CreateReadAloudExerciseModel exerciseModel, int lessonItemId)
    {
        return Ok(await _exerciseService.CreateExercise(exerciseModel, lessonItemId));
    }

    [HttpPost, Authorize(Roles = RoleNames.Admin)]
    [Route("lesson-items/{lessonItemId}/reading-exercises")]
    public async Task<ActionResult<Exercise>> CreateReadingExercise(CreateReadingExerciseModel exerciseModel, int lessonItemId)
    {
        return Ok(await _exerciseService.CreateExercise(exerciseModel, lessonItemId));
    }
    [HttpPost, Authorize(Roles = RoleNames.Admin)]
    [Route("lesson-items/{lessonItemId}/repeat-audio-exercises")]
    public async Task<ActionResult<Exercise>> CreateRepeatAudioExercise(CreateRepeatAudioExerciseModel exerciseModel, int lessonItemId)
    {
        return Ok(await _exerciseService.CreateExercise(exerciseModel, lessonItemId));
    }
    [HttpPost, Authorize(Roles = RoleNames.Admin)]
    [Route("lesson-items/{lessonItemId}/short-listening-exercises")]
    public async Task<ActionResult<Exercise>> CreateShortListeningExercise(CreateShortListeningExerciseModel exerciseModel, int lessonItemId)
    {
        return Ok(await _exerciseService.CreateExercise(exerciseModel, lessonItemId));
    }
    [HttpPost, Authorize(Roles = RoleNames.Admin)]
    [Route("lesson-items/{lessonItemId}/speech-exercises")]
    public async Task<ActionResult<Exercise>> CreateSpeechExercise(CreateSpeechExerciseModel exerciseModel, int lessonItemId) 
    {
        return Ok(await _exerciseService.CreateExercise(exerciseModel, lessonItemId));
    }


}
