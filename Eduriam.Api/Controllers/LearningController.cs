using Eduriam.Application.Models;
using Eduriam.Application.Models.Exercises.Outbound;
using Eduriam.Application.Models.Lessons;
using Eduriam.Application.Services.Contracts;
using Eduriam.Data.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

[ApiController]
public class LearningController : ControllerBase
{
    private readonly ILearningService _learningService;

    public LearningController(ILearningService learningService)
    {
        _learningService = learningService;
    }

    [HttpGet, Authorize]
    [Route("/user/courses/{courseId}/study-session")]
    public async Task<ActionResult<IEnumerable<GetExerciseModel>>> GetStudySession(int courseId, [FromQuery] SessionFilter filter)
    {
        return Ok(await _learningService.GetStudySession(courseId, filter));
    }

    [HttpPost, Authorize]
    [Route("/user/courses/{courseId}/study-session")]
    public async Task<ActionResult<PostSessionRespModel>> PostStudySessionResults(IEnumerable<ExerciseAnswerModel> exerciseAnswers, int courseId)
    {
        return Ok(await _learningService.PostStudySessionResults(exerciseAnswers, courseId));
    }

    [HttpGet, Authorize]
    [Route("/user/courses/{courseId}/study-map")]
    public async Task<ActionResult<IEnumerable<GetMapLessonModel>>> GetStudyMap(int courseId, [FromQuery] StudyMapFilter filter)
    {
        return Ok(await _learningService.GetStudyMap(courseId, filter));
    }

    [HttpPut, Authorize]
    [Route("/user/courses/{courseId}/study-map/active/{lessonId}")]
    public async Task<ActionResult> ChangeActiveLesson(int courseId, int lessonId)
    {
        await _learningService.ChangeSelectedLesson(courseId, lessonId);
        return NoContent();
    }

}
