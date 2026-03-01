using Eduriam.Application.Models;
using Eduriam.Application.Models.Exercises.Outbound;
using Eduriam.Application.Models.Lessons;
using Eduriam.Application.Services;
using Eduriam.Api.Models;
using Eduriam.Data.Filters;
using Microsoft.AspNetCore.Mvc;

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

    [HttpGet("study-maps/courses/{courseId}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<IReadOnlyList<GetMapLessonModel>>))]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<GetMapLessonModel>>>> GetStudyMap(int courseId, [FromQuery] StudyMapFilter filter)
    {
        var result = await learningService.GetStudyMapAsync(courseId, filter);
        return Collection(result);
    }
}
