using Eduriam.Application.Models;
using Eduriam.Application.Models.Exercises.Outbound;
using Eduriam.Application.Models.Lessons;
using Eduriam.Application.Services.Contracts;
using Eduriam.Data.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

public class LearningController(ILearningService learningService) : BaseApiController
{
    [HttpGet("study-sessions/courses/{courseId}"), Authorize]
    public async Task<ActionResult<IEnumerable<GetExerciseModel>>> GetStudySession(int courseId, [FromQuery] SessionFilter filter)
    {
        return Ok(await learningService.GetStudySessionAsync(courseId, filter));
    }

    [HttpPost("study-sessions/courses/{courseId}/results"), Authorize]
    public async Task<ActionResult<PostSessionRespModel>> PostStudySessionResults(IEnumerable<ExerciseAnswerModel> exerciseAnswers, int courseId)
    {
        return Ok(await learningService.PostStudySessionResultsAsync(exerciseAnswers, courseId));
    }

    [HttpGet("study-maps/courses/{courseId}"), Authorize]
    public async Task<ActionResult<IEnumerable<GetMapLessonModel>>> GetStudyMap(int courseId, [FromQuery] StudyMapFilter filter)
    {
        return Ok(await learningService.GetStudyMapAsync(courseId, filter));
    }

    [HttpPut("study-maps/courses/{courseId}/active-lesson/{lessonId}"), Authorize]
    public async Task<ActionResult> ChangeActiveLesson(int courseId, int lessonId)
    {
        await learningService.ChangeSelectedLessonAsync(courseId, lessonId);
        return NoContent();
    }
}
