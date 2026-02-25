using Eduriam.Api.Areas.Cms.Models;
using Eduriam.Application.Models.Lessons;
using Eduriam.Application.Services;
using Eduriam.Data.Entities;
using Eduriam.Data.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Cms.Controllers;

public class LessonsController(ILessonService lessonService) : BaseCmsApiController
{
    [HttpPost("courses/{courseId}")]
    public async Task<ActionResult<CreateLessonRespModel>> CreateBuiltinLesson(int courseId, CreateBuiltinLessonModel lessonModel)
    {
        return Ok(await lessonService.CreateBuiltinLessonAsync(lessonModel, courseId));
    }

    [HttpGet("in-course/{courseId}")]
    public async Task<ActionResult<IEnumerable<GetLessonBriefModel>>> GetLessons(int courseId, [FromQuery] LessonFilter filter)
    {
        return Ok(await lessonService.GetLessonsInCourseAsync(courseId, filter));
    }

    [HttpGet("{lessonId}")]
    public async Task<ActionResult<Lesson>> GetLesson(int lessonId)
    {
        return Ok(await lessonService.GetLessonByIdAsync(lessonId));
    }

    [HttpPut("{lessonId}")]
    public async Task<ActionResult> UpdateLesson(int lessonId, UpdateLessonModel model)
    {
        var lesson = new Lesson
        {
            Name = model.Name,
            Description = model.Description,
            BackgroundImageUrl = model.BackgroundImageUrl,
            Icon = model.Icon,
            Order = model.Order
        };
        await lessonService.UpdateLessonAsync(lessonId, lesson);
        return NoContent();
    }

    [HttpDelete("{lessonId}")]
    public async Task<ActionResult> DeleteLesson(int lessonId)
    {
        await lessonService.DeleteLessonAsync(lessonId);
        return NoContent();
    }
}
