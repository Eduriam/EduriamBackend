using Eduriam.Application.Models;
using Eduriam.Application.Services;
using Eduriam.Data.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

public class LearningController(ILearningService learningService) : BaseApiController
{
    [HttpGet("study-sessions/courses/{courseId}")]
    public async Task<IActionResult> GetStudySession(int courseId, [FromQuery] SessionFilter filter)
    {
        return Ok(await learningService.GetStudySessionAsync(courseId, filter));
    }

    [HttpPost("study-sessions/courses/{courseId}/results")]
    public async Task<IActionResult> PostStudySessionResults(int courseId, IEnumerable<ExerciseAnswerModel> exerciseAnswers)
    {
        return Ok(await learningService.PostStudySessionResultsAsync(exerciseAnswers, courseId));
    }
}
