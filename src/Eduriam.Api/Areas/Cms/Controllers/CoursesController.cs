using Eduriam.Application.Models.Base;
using Eduriam.Application.Models.Courses;
using Eduriam.Application.Models.Courses.Catalog;
using Eduriam.Application.Services;
using Eduriam.Data.Entities;
using Eduriam.Data.Filters;
using Eduriam.Data.Results;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Cms.Controllers;

public class CoursesController(ICourseService courseService) : BaseCmsApiController
{
    [HttpPost]
    public async Task<ActionResult<EntityBaseModel>> CreateCourse([FromBody] CourseCreateModel model)
    {
        var id = await courseService.CreateCourseAsync(model);
        return CreatedSingleAtAction(nameof(GetCourseById), new { courseId = id }, new EntityBaseModel(id));
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ProductModelBase>>> GetCourses([FromQuery] PaginationFilter filter)
    {
        var result = await courseService.GetProductsAsync(filter);
        return Collection(result);
    }

    [HttpGet("{courseId:int}")]
    public async Task<ActionResult<Product>> GetCourseById(int courseId)
    {
        var course = await courseService.GetCourseByIdAsync(courseId);

        if (course is null)
            return NotFound();

        return Single(course);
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
