using Eduriam.Application.Models.Lessons;
using Eduriam.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

public class LessonController(ILessonService lessonService) : BaseApiController
{
    [HttpGet("{lessonId:int}/in-course/{courseId:int}")]
    public async Task<ActionResult<GetLessonModel>> GetLesson(int courseId, int lessonId)
        => Single(await lessonService.GetLessonAsync(courseId, lessonId));
}
