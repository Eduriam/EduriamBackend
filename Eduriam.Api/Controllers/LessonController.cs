using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Eduriam.Data.Filters;
using Eduriam.Application.Services.Contracts;
using Eduriam.Application.Models.Lessons;

namespace Eduriam.Api.Controllers;

[ApiController]
public class LessonController : ControllerBase
{
    private readonly ILessonService _lessonService;

    public LessonController(ILessonService lessonService)
    {
        _lessonService = lessonService;
    }

    [HttpPost, Authorize(Roles = "ADMIN")]
    [Route("courses/{courseId}/lessons")]
    public async Task<ActionResult<CreateLessonRespModel>> CreateBuiltinLesson(CreateBuiltinLessonModel lessonModel, long courseId)
    {
        return Ok(await _lessonService.CreateBuiltinLesson(lessonModel, courseId));
    }

    [HttpPost, Authorize(Roles = "PREMIUM_USER,ADMIN")]
    [Route("user/courses/{courseId}/lessons")]
    public async Task<ActionResult<CreateLessonRespModel>> CreateCustomLesson(CreateCustomLessonModel lessonModel, long courseId)
    {
        return Ok(await _lessonService.CreateCustomLesson(lessonModel, courseId));
    }

    [HttpPut, Authorize(Roles = "ADMIN")]
    [Route("topics/{topicId}/lessons/{lessonId}")]
    public async Task<ActionResult> AddLessonToTopic(long topicId, long lessonId)
    {
        await _lessonService.AddLessonToTopic(topicId, lessonId);
        return NoContent();
    }

    [HttpDelete, Authorize(Roles = "ADMIN")]
    [Route("topics/{topicId}/lessons/{lessonId}")]
    public async Task<ActionResult> RemoveLessonFromTopic(long topicId, long lessonId)
    {
        await _lessonService.RemoveLessonFromTopic(topicId, lessonId);
        return NoContent();
    }

    [HttpGet, Authorize]
    [Route("user/courses/{courseId}/lessons")]
    public async Task<ActionResult<IEnumerable<GetLessonBriefModel>>> GetLessons(long courseId, [FromQuery] LessonFilter filter)
    {
        return Ok(await _lessonService.GetLessonsInCourse(courseId, filter));
    }

    [HttpGet, Authorize]
    [Route("user/courses/{courseId}/lessons/{lessonId}")]
    public async Task<ActionResult<IEnumerable<GetLessonModel>>> GetLesson(long courseId, long lessonId)
    {
        return Ok(await _lessonService.GetLesson(courseId, lessonId));
    }

    [HttpPatch, Authorize]
    [Route("/user/courses/{courseId}/lessons/{lessonId}")]
    public async Task<ActionResult<GetLessonModel>> ModifyLessonStatus(long courseId, long lessonId, LessonStatusModel lessonStatusModel)
    {
        await _lessonService.ModifyLessonStatus(courseId, lessonId, lessonStatusModel);
        return Ok(await _lessonService.GetLesson(courseId, lessonId));
    }

    [HttpDelete, Authorize]
    [Route("/user/courses/{courseId}/lessons/{lessonId}")]
    public async Task<ActionResult> DeleteCustomLesson(long courseId, long lessonId)
    {
        await _lessonService.DeleteCustomLesson(courseId, lessonId);
        return NoContent();
    }

    [HttpPut, Authorize]
    [Route("/user/courses/{courseId}/lessons/{lessonId}")]
    public async Task<ActionResult<GetLessonModel>> ModifyCustomLesson(long courseId, long lessonId, ModifyLessonModel modifyLessonModel)
    {
        await _lessonService.ModifyCustomLesson(courseId, lessonId, modifyLessonModel);
        return Ok(await _lessonService.GetLesson(courseId, lessonId));
    }

    [HttpPut, Authorize]
    [Route("user/courses/{courseId}/lessons/{lessonId}/feedback")]
    public async Task<ActionResult<GetLessonModel>> ChangeFeedback(long courseId, long lessonId, LessonFeedbackModel feedbackModel)
    {
        await _lessonService.ChangeFeedback(courseId, lessonId, feedbackModel);
        return Ok(await _lessonService.GetLesson(courseId, lessonId));
    }

}
