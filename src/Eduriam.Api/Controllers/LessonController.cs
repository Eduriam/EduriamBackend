using Microsoft.AspNetCore.Mvc;
using Eduriam.Application.Services;

namespace Eduriam.Api.Controllers;

public class LessonController(ILessonService lessonService) : BaseApiController
{
    [HttpGet("{lessonId:int}/in-course/{courseId:int}")]
    public async Task<IActionResult> GetLesson(int courseId, int lessonId)
    {
        return Ok(await lessonService.GetLessonAsync(courseId, lessonId));
    }
}
