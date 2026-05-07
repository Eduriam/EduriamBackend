using Eduriam.Application.Models.Lessons;
using Eduriam.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

public class LessonController(ILessonService lessonService) : BaseApiController
{
    [HttpGet("{lessonId:int}")]
    public async Task<ActionResult<GetLessonModel>> GetLesson(int lessonId)
        => Single(await lessonService.GetLessonAsync(lessonId));
}
