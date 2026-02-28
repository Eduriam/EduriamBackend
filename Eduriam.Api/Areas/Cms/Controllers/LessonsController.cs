using Eduriam.Application.Models.Lessons;
using Eduriam.Application.Services;
using Eduriam.Data.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Cms.Controllers;

public class LessonsController(ILessonService lessonService) : BaseCmsApiController
{
    [HttpPost]
    public async Task<ActionResult> CreateLesson(CreateLessonModel model)
    {
        var id = await lessonService.CreateLessonAsync(model);
        return CreatedAtAction(nameof(GetLesson), new { lessonId = id }, new { id });
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GetLessonBriefModel>>> GetLessons([FromQuery] int sectionId)
    {
        return Ok(await lessonService.GetLessonsInSectionAsync(sectionId));
    }

    [HttpGet("{lessonId}")]
    public async Task<ActionResult<Lesson>> GetLesson(int lessonId)
    {
        return Ok(await lessonService.GetLessonByIdAsync(lessonId));
    }

    [HttpPut("{lessonId}")]
    public async Task<ActionResult> UpdateLesson(int lessonId, UpdateLessonModel model)
    {
        await lessonService.UpdateLessonAsync(lessonId, model);
        return NoContent();
    }

    [HttpDelete("{lessonId}")]
    public async Task<ActionResult> DeleteLesson(int lessonId)
    {
        await lessonService.DeleteLessonAsync(lessonId);
        return NoContent();
    }
}
