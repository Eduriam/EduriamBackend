using Eduriam.Application.Models.Courses;
using Eduriam.Application.Services;
using Eduriam.Data.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Cms.Controllers;

public class CoursesController(ICourseService courseService) : BaseCmsApiController
{
    [HttpPost]
    public async Task<IActionResult> CreateCourse([FromBody] CourseCreateModel model)
    {
        var id = await courseService.CreateCourseAsync(model);
        return CreatedSingleAtAction(nameof(GetCourseById), new { courseId = id }, new { id });
    }

    [HttpGet]
    public async Task<IActionResult> GetCourses([FromQuery] PaginationFilter filter)
    {
        var result = await courseService.GetCoursesAsync(filter);
        return Collection(result);
    }

    [HttpGet("{courseId:int}")]
    public async Task<IActionResult> GetCourseById(int courseId)
    {
        return Single(await courseService.GetCourseByIdAsync(courseId));
    }

    [HttpPut("{courseId:int}")]
    public async Task<IActionResult> UpdateCourse(int courseId, [FromBody] CourseUpdateModel model)
    {
        await courseService.UpdateCourseAsync(courseId, model);
        return NoContent();
    }

    [HttpDelete("{courseId:int}")]
    public async Task<IActionResult> DeleteCourse(int courseId)
    {
        await courseService.DeleteCourseAsync(courseId);
        return NoContent();
    }
}
