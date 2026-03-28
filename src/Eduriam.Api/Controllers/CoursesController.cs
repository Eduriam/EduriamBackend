using Eduriam.Application.Services;
using Eduriam.Data.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

public class CoursesController(ICourseService courseService) : BaseApiController
{
    [HttpGet]
    public async Task<IActionResult> GetCourses([FromQuery] PaginationFilter filter)
    {                      
        var result = await courseService.GetCoursesAsync(filter);
        return Collection(result);
    }
}
