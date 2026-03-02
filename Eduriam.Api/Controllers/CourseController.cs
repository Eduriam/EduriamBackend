using Eduriam.Application.Models.Courses;
using Eduriam.Application.Services;
using Eduriam.Data.Filters;
using Microsoft.AspNetCore.Mvc;
using Eduriam.Application.Models.Base;

namespace Eduriam.Api.Controllers;

public class CourseController(ICourseService courseService) : BaseApiController
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<IReadOnlyList<GetCourseModel>>))]
    public async Task<IActionResult> GetCourses([FromQuery] PaginationFilter filter)
    {                      
        var result = await courseService.GetCoursesAsync(filter);
        return Collection(result);
    }
}
