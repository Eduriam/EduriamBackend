using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Models.Atoms;
using Eduriam.Application.Models.Base;
using Eduriam.Application.Models.Lessons;
using Eduriam.Application.Services;
using Eduriam.Data.Results;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Cms.Controllers;

public class LessonsController(ILessonService lessonService) : BaseCmsApiController
{
    [HttpPost]
    public async Task<ActionResult<CreatedEntityIdModel>> CreateLesson([FromBody] LessonCreateModel model)
    {
        var id = await lessonService.CreateLessonAsync(model);
        return CreatedSingleAtAction(nameof(GetLessonById), new { lessonId = id }, new CreatedEntityIdModel(id));
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<LessonModel>>> GetLessons([FromQuery] LessonFilter filter)
        => Collection(await lessonService.GetLessonsAsync(filter));

    [HttpGet("{lessonId:int}")]
    public async Task<ActionResult<LessonModel>> GetLessonById(int lessonId)
    {
        var lesson = await lessonService.GetLessonByIdAsync(lessonId);
        if (lesson is null)
            return NotFound();

        return Single(lesson);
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
