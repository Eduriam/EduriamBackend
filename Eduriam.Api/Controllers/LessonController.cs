using Microsoft.AspNetCore.Mvc;
using Eduriam.Application.Models.Lessons;
using Eduriam.Application.Services;

namespace Eduriam.Api.Controllers;

public class LessonController(ILessonService lessonService) : BaseApiController
{
    [HttpGet("{lessonId}/in-course/{courseId}")]
    public async Task<ActionResult<GetLessonModel>> GetLesson(int courseId, int lessonId)
    {
        return Ok(await lessonService.GetLessonAsync(courseId, lessonId));
    }

    [HttpPut("{lessonId}/in-course/{courseId}/feedback")]
    public async Task<ActionResult<GetLessonModel>> ChangeFeedback(int courseId, int lessonId, LessonFeedbackModel feedbackModel)
    {
        await lessonService.ChangeFeedbackAsync(courseId, lessonId, feedbackModel);
        return Ok(await lessonService.GetLessonAsync(courseId, lessonId));
    }
}
