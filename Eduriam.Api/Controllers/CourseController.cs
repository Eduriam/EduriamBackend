using Eduriam.Application.Models.Courses;
using Eduriam.Application.Services;
using Eduriam.Api.Models;
using Eduriam.Data.Constants;
using Eduriam.Data.Entities;
using Eduriam.Data.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

public class CourseController(ICourseService courseService) : BaseApiController
{
    [HttpPost, Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult> CreateCourse(Course course)
    {
        await courseService.CreateCourseAsync(course);
        return Ok();
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<IReadOnlyList<GetCourseModel>>))]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<GetCourseModel>>>> GetCourses([FromQuery] CourseFilter filter)
    {                      
        var result = await courseService.GetCoursesAsync(filter);
        return Collection(result);
    }
}