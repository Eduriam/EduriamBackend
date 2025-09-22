using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Eduriam.Data.Filters;
using Eduriam.Application.Services.Contracts;
using Eduriam.Application.Models.Lessons;
using Eduriam.Data.Constants;

namespace Eduriam.Api.Controllers;

[ApiController]
public class LessonController : ControllerBase
{
    private readonly ILessonService _lessonService;

    public LessonController(ILessonService lessonService)
    {
        _lessonService = lessonService;
    }

    [HttpPost, Authorize(Roles = RoleNames.Admin)]
    [Route("courses/{courseId}/lessons")]
    public async Task<ActionResult<CreateLessonRespModel>> CreateBuiltinLesson(CreateBuiltinLessonModel lessonModel, int courseId)
    {
        return Ok(await _lessonService.CreateBuiltinLesson(lessonModel, courseId));
    }

    [HttpPost, Authorize(Roles = $"{RoleNames.PremiumUser},{RoleNames.Admin}")]
    [Route("user/courses/{courseId}/lessons")]
    public async Task<ActionResult<CreateLessonRespModel>> CreateCustomLesson(CreateCustomLessonModel lessonModel, int courseId)
    {
        return Ok(await _lessonService.CreateCustomLesson(lessonModel, courseId));
    }

    [HttpPut, Authorize(Roles = RoleNames.Admin)]
    [Route("topics/{topicId}/lessons/{lessonId}")]
    public async Task<ActionResult> AddLessonToTopic(int topicId, int lessonId)
    {
        await _lessonService.AddLessonToTopic(topicId, lessonId);
        return NoContent();
    }

    [HttpDelete, Authorize(Roles = RoleNames.Admin)]
    [Route("topics/{topicId}/lessons/{lessonId}")]
    public async Task<ActionResult> RemoveLessonFromTopic(int topicId, int lessonId)
    {
        await _lessonService.RemoveLessonFromTopic(topicId, lessonId);
        return NoContent();
    }

    [HttpGet, Authorize]
    [Route("user/courses/{courseId}/lessons")]
    public async Task<ActionResult<IEnumerable<GetLessonBriefModel>>> GetLessons(int courseId, [FromQuery] LessonFilter filter)
    {
        return Ok(await _lessonService.GetLessonsInCourse(courseId, filter));
    }

    [HttpGet, Authorize]
    [Route("user/courses/{courseId}/lessons/{lessonId}")]
    public async Task<ActionResult<IEnumerable<GetLessonModel>>> GetLesson(int courseId, int lessonId)
    {
        return Ok(await _lessonService.GetLesson(courseId, lessonId));
    }

    [HttpPatch, Authorize]
    [Route("/user/courses/{courseId}/lessons/{lessonId}")]
    public async Task<ActionResult<GetLessonModel>> ModifyLessonStatus(int courseId, int lessonId, LessonStatusModel lessonStatusModel)
    {
        await _lessonService.ModifyLessonStatus(courseId, lessonId, lessonStatusModel);
        return Ok(await _lessonService.GetLesson(courseId, lessonId));
    }

    [HttpDelete, Authorize]
    [Route("/user/courses/{courseId}/lessons/{lessonId}")]
    public async Task<ActionResult> DeleteCustomLesson(int courseId, int lessonId)
    {
        await _lessonService.DeleteCustomLesson(courseId, lessonId);
        return NoContent();
    }

    [HttpPut, Authorize]
    [Route("/user/courses/{courseId}/lessons/{lessonId}")]
    public async Task<ActionResult<GetLessonModel>> ModifyCustomLesson(int courseId, int lessonId, ModifyLessonModel modifyLessonModel)
    {
        await _lessonService.ModifyCustomLesson(courseId, lessonId, modifyLessonModel);
        return Ok(await _lessonService.GetLesson(courseId, lessonId));
    }

    [HttpPut, Authorize]
    [Route("user/courses/{courseId}/lessons/{lessonId}/feedback")]
    public async Task<ActionResult<GetLessonModel>> ChangeFeedback(int courseId, int lessonId, LessonFeedbackModel feedbackModel)
    {
        await _lessonService.ChangeFeedback(courseId, lessonId, feedbackModel);
        return Ok(await _lessonService.GetLesson(courseId, lessonId));
    }

}
