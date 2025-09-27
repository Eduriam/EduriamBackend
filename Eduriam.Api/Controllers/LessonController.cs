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
        return Ok(await lessonService.CreateBuiltinLesson(lessonModel, courseId));
    }

    [HttpPost("custom"), Authorize(Roles = $"{RoleNames.PremiumUser},{RoleNames.Admin}")]
    public async Task<ActionResult<CreateLessonRespModel>> CreateCustomLesson(CreateCustomLessonModel lessonModel, [FromQuery] int courseId)
    {
        return Ok(await lessonService.CreateCustomLesson(lessonModel, courseId));
    }

    [HttpPut("{lessonId}/topics/{topicId}"), Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult> AddLessonToTopic(int topicId, int lessonId)
    {
        await lessonService.AddLessonToTopic(topicId, lessonId);
        return NoContent();
    }

    [HttpDelete("{lessonId}/topics/{topicId}"), Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult> RemoveLessonFromTopic(int topicId, int lessonId)
    {
        await lessonService.RemoveLessonFromTopic(topicId, lessonId);
        return NoContent();
    }

    [HttpGet("in-course/{courseId}"), Authorize]
    public async Task<ActionResult<IEnumerable<GetLessonBriefModel>>> GetLessons(int courseId, [FromQuery] LessonFilter filter)
    {
        return Ok(await lessonService.GetLessonsInCourse(courseId, filter));
    }

    [HttpGet("{lessonId}/in-course/{courseId}"), Authorize]
    public async Task<ActionResult<GetLessonModel>> GetLesson(int courseId, int lessonId)
    {
        return Ok(await lessonService.GetLesson(courseId, lessonId));
    }

    [HttpPatch("{lessonId}/in-course/{courseId}/status"), Authorize]
    public async Task<ActionResult<GetLessonModel>> ModifyLessonStatus(int courseId, int lessonId, LessonStatusModel lessonStatusModel)
    {
        await lessonService.ModifyLessonStatus(courseId, lessonId, lessonStatusModel);
        return Ok(await lessonService.GetLesson(courseId, lessonId));
    }

    [HttpDelete("{lessonId}/in-course/{courseId}"), Authorize]
    public async Task<ActionResult> DeleteCustomLesson(int courseId, int lessonId)
    {
        await lessonService.DeleteCustomLesson(courseId, lessonId);
        return NoContent();
    }

    [HttpPut("{lessonId}/in-course/{courseId}"), Authorize]
    public async Task<ActionResult<GetLessonModel>> ModifyCustomLesson(int courseId, int lessonId, ModifyLessonModel modifyLessonModel)
    {
        await lessonService.ModifyCustomLesson(courseId, lessonId, modifyLessonModel);
        return Ok(await lessonService.GetLesson(courseId, lessonId));
    }

    [HttpPut("{lessonId}/in-course/{courseId}/feedback"), Authorize]
    public async Task<ActionResult<GetLessonModel>> ChangeFeedback(int courseId, int lessonId, LessonFeedbackModel feedbackModel)
    {
        await lessonService.ChangeFeedback(courseId, lessonId, feedbackModel);
        return Ok(await lessonService.GetLesson(courseId, lessonId));
    }
}
