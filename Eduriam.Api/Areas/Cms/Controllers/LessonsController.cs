using Eduriam.Application.Models.Atoms;
using Eduriam.Application.Models.Lessons;
using Eduriam.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Cms.Controllers;

public class LessonsController(ILessonService lessonService) : BaseCmsApiController
{
    [HttpPost]
    public async Task<IActionResult> CreateLesson(CreateLessonModel model)
    {
        var id = await lessonService.CreateLessonAsync(model);
        return CreatedAtAction(nameof(GetLesson), new { lessonId = id }, new { id });
    }

    [HttpGet]
    public async Task<IActionResult> GetLessons([FromQuery] int sectionId)
    {
        return Ok(await lessonService.GetLessonsInSectionAsync(sectionId));
    }

    [HttpGet("{lessonId}")]
    public async Task<IActionResult> GetLesson(int lessonId)
    {
        return Ok(await lessonService.GetLessonByIdAsync(lessonId));
    }

    [HttpPut("{lessonId}")]
    public async Task<IActionResult> UpdateLesson(int lessonId, UpdateLessonModel model)
    {
        await lessonService.UpdateLessonAsync(lessonId, model);
        return NoContent();
    }

    [HttpDelete("{lessonId}")]
    public async Task<IActionResult> DeleteLesson(int lessonId)
    {
        await lessonService.DeleteLessonAsync(lessonId);
        return NoContent();
    }

    [HttpPut("{lessonId}/atoms/{atomId}")]
    public async Task<IActionResult> AddAtomToLesson(int lessonId, int atomId, [FromBody] AtomAddToLessonModel model)
    {
        await lessonService.AddAtomAsync(model, lessonId, atomId);
        return NoContent();
    }
}
