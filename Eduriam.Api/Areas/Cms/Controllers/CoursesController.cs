using Eduriam.Application.Models.Courses;
using Eduriam.Application.Services;
using Eduriam.Data.Entities;
using Eduriam.Data.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Cms.Controllers;

public class CoursesController(ICourseService courseService) : BaseCmsApiController
{
    [HttpPost]
    public async Task<ActionResult> CreateCourse(CreateCourseModel model)
    {
        var id = await courseService.CreateCourseAsync(model);
        return CreatedAtAction(nameof(GetCourse), new { courseId = id }, new { id });
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GetCourseModel>>> GetCourses([FromQuery] CourseFilter filter)
    {
        return Ok(await courseService.GetCoursesAsync(filter));
    }

    [HttpGet("{courseId}")]
    public async Task<ActionResult<Course>> GetCourse(int courseId)
    {
        return Ok(await courseService.GetCourseByIdAsync(courseId));
    }

    [HttpPut("{courseId}")]
    public async Task<ActionResult> UpdateCourse(int courseId, UpdateCourseModel model)
    {
        await courseService.UpdateCourseAsync(courseId, model);
        return NoContent();
    }

    [HttpDelete("{courseId}")]
    public async Task<ActionResult> DeleteCourse(int courseId)
    {
        await courseService.DeleteCourseAsync(courseId);
        return NoContent();
    }
}
