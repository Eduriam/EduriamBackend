using Eduriam.Application.Models;
using Eduriam.Application.Services;
using Eduriam.Data.Filters;
using Microsoft.AspNetCore.Mvc;
using Eduriam.Application.Models.Exercises;

namespace Eduriam.Api.Controllers;

public class LearningController(ILearningService learningService) : BaseApiController
{
    [HttpGet("study-sessions/courses/{courseId}")]
    public async Task<ActionResult<IEnumerable<GetExerciseModel>>> GetStudySession(int courseId, [FromQuery] SessionFilter filter)
    {
        return Ok(await learningService.GetStudySessionAsync(courseId, filter));
    }

    [HttpPost("study-sessions/courses/{courseId}/results")]
    public async Task<ActionResult<PostSessionRespModel>> PostStudySessionResults(int courseId, IEnumerable<ExerciseAnswerModel> exerciseAnswers)
    {
        return Ok(await learningService.PostStudySessionResultsAsync(exerciseAnswers, courseId));
    }
}
