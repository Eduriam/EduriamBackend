using Eduriam.Application.Models.Atoms;
using Eduriam.Application.Models.Lessons;
using Eduriam.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Cms.Controllers;

public class LessonsController(ILessonService lessonService) : BaseCmsApiController
{
    [HttpPost]
    public async Task<IActionResult> CreateLesson([FromBody] LessonCreateModel model)
    {
        var id = await lessonService.CreateLessonAsync(model);
        return CreatedSingleAtAction(nameof(GetLessonById), new { lessonId = id }, new { id });
    }

    [HttpGet]
    public async Task<IActionResult> GetLessons([FromQuery] LessonFilter filter)
    {
        return Collection(await lessonService.GetLessonsAsync(filter));
    }

    [HttpGet("{lessonId:int}")]
    public async Task<IActionResult> GetLessonById(int lessonId)
    {
        return Single(await lessonService.GetLessonByIdAsync(lessonId));
    }

    [HttpPut("{lessonId:int}")]
    public async Task<IActionResult> UpdateLesson(int lessonId, [FromBody] LessonUpdateModel model)
    {
        await lessonService.UpdateLessonAsync(lessonId, model);
        return NoContent();
    }

    [HttpDelete("{lessonId:int}")]
    public async Task<IActionResult> DeleteLesson(int lessonId)
    {
        await lessonService.DeleteLessonAsync(lessonId);
        return NoContent();
    }

    [HttpPost("{lessonId:int}/atoms/{atomId:int}")]
    public async Task<IActionResult> AddAtomToLesson(int lessonId, int atomId, [FromBody] AtomAddToLessonModel model)
    {
        await lessonService.AddAtomAsync(model, lessonId, atomId);
        return NoContent();
    }
}
