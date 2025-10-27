using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Eduriam.Data.Filters;
using Eduriam.Application.Services.Contracts;
using Eduriam.Application.Models.Lessons;
using Eduriam.Data.Constants;

namespace Eduriam.Api.Controllers;

public class LessonController(ILessonService lessonService) : BaseApiController
{
    [HttpPost("builtin"), Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult<CreateLessonRespModel>> CreateBuiltinLesson(CreateBuiltinLessonModel lessonModel, [FromQuery] int courseId)
    {
        return Ok(await lessonService.CreateBuiltinLessonAsync(lessonModel, courseId));
    }

    [HttpGet("in-course/{courseId}")]
    public async Task<ActionResult<IEnumerable<GetLessonBriefModel>>> GetLessons(int courseId, [FromQuery] LessonFilter filter)
    {
        return Ok(await lessonService.GetLessonsInCourseAsync(courseId, filter));
    }

    [HttpGet("{lessonId}/in-course/{courseId}")]
    public async Task<ActionResult<GetLessonModel>> GetLesson(int courseId, int lessonId)
    {
        return Ok(await lessonService.GetLessonAsync(courseId, lessonId));
    }

    [HttpPatch("{lessonId}/in-course/{courseId}/status")]
    public async Task<ActionResult<GetLessonModel>> ModifyLessonStatus(int courseId, int lessonId, LessonStatusModel lessonStatusModel)
    {
        await lessonService.ModifyLessonStatusAsync(courseId, lessonId, lessonStatusModel);
        return Ok(await lessonService.GetLessonAsync(courseId, lessonId));
    }

    [HttpPut("{lessonId}/in-course/{courseId}/feedback")]
    public async Task<ActionResult<GetLessonModel>> ChangeFeedback(int courseId, int lessonId, LessonFeedbackModel feedbackModel)
    {
        await lessonService.ChangeFeedbackAsync(courseId, lessonId, feedbackModel);
        return Ok(await lessonService.GetLessonAsync(courseId, lessonId));
    }
}
