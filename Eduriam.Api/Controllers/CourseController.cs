using Eduriam.Application.Models.Courses;
using Eduriam.Application.Services.Contracts;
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
    public async Task<ActionResult<IEnumerable<GetCourseModel>>> GetCourses([FromQuery] CourseFilter filter)
    {                      
        return Ok(await courseService.GetCoursesAsync(filter));
    }

    [HttpGet("my-courses")]
    public async Task<ActionResult<IEnumerable<GetCourseModel>>> GetUserCourses()
    {
        return Ok(await courseService.GetUserCoursesAsync());
    }

    [HttpPut("{courseId}/enroll")]
    public async Task<ActionResult> AddCourse(AddCourseModel course, int courseId)
    {
        await courseService.AddUserWithTopicsAsync(course, courseId);
        return NoContent();
    }

    [HttpPut("{courseId}/select")]
    public async Task<ActionResult> SelectCourse(int courseId)
    {
        await courseService.SelectCourseAsync(courseId);
        return NoContent();
    }
}