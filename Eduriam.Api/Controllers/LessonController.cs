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

    [HttpPost("custom"), Authorize(Roles = $"{RoleNames.PremiumUser},{RoleNames.Admin}")]
    public async Task<ActionResult<CreateLessonRespModel>> CreateCustomLesson(CreateCustomLessonModel lessonModel, [FromQuery] int courseId)
    {
        return Ok(await lessonService.CreateCustomLessonAsync(lessonModel, courseId));
    }

    [HttpPut("{lessonId}/topics/{topicId}"), Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult> AddLessonToTopic(int topicId, int lessonId)
    {
        await lessonService.AddLessonToTopicAsync(topicId, lessonId);
        return NoContent();
    }

    [HttpDelete("{lessonId}/topics/{topicId}"), Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult> RemoveLessonFromTopic(int topicId, int lessonId)
    {
        await lessonService.RemoveLessonFromTopicAsync(topicId, lessonId);
        return NoContent();
    }

    [HttpGet("in-course/{courseId}"), Authorize]
    public async Task<ActionResult<IEnumerable<GetLessonBriefModel>>> GetLessons(int courseId, [FromQuery] LessonFilter filter)
    {
        return Ok(await lessonService.GetLessonsInCourseAsync(courseId, filter));
    }

    [HttpGet("{lessonId}/in-course/{courseId}"), Authorize]
    public async Task<ActionResult<GetLessonModel>> GetLesson(int courseId, int lessonId)
    {
        return Ok(await lessonService.GetLessonAsync(courseId, lessonId));
    }

    [HttpPatch("{lessonId}/in-course/{courseId}/status"), Authorize]
    public async Task<ActionResult<GetLessonModel>> ModifyLessonStatus(int courseId, int lessonId, LessonStatusModel lessonStatusModel)
    {
        await lessonService.ModifyLessonStatusAsync(courseId, lessonId, lessonStatusModel);
        return Ok(await lessonService.GetLessonAsync(courseId, lessonId));
    }

    [HttpDelete("{lessonId}/in-course/{courseId}"), Authorize]
    public async Task<ActionResult> DeleteCustomLesson(int courseId, int lessonId)
    {
        await lessonService.DeleteCustomLessonAsync(courseId, lessonId);
        return NoContent();
    }

    [HttpPut("{lessonId}/in-course/{courseId}"), Authorize]
    public async Task<ActionResult<GetLessonModel>> ModifyCustomLesson(int courseId, int lessonId, ModifyLessonModel modifyLessonModel)
    {
        await lessonService.ModifyCustomLessonAsync(courseId, lessonId, modifyLessonModel);
        return Ok(await lessonService.GetLessonAsync(courseId, lessonId));
    }

    [HttpPut("{lessonId}/in-course/{courseId}/feedback"), Authorize]
    public async Task<ActionResult<GetLessonModel>> ChangeFeedback(int courseId, int lessonId, LessonFeedbackModel feedbackModel)
    {
        await lessonService.ChangeFeedbackAsync(courseId, lessonId, feedbackModel);
        return Ok(await lessonService.GetLessonAsync(courseId, lessonId));
    }
}
