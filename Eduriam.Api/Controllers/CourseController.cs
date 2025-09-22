using Eduriam.Application.Models.Courses;
using Eduriam.Application.Models.Topics;
using Eduriam.Application.Services.Contracts;
using Eduriam.Data.Constants;
using Eduriam.Data.Entities;
using Eduriam.Data.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

[ApiController]
public class CourseController : ControllerBase
{
    private readonly ICourseService _courseService;

    public CourseController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpPost, Authorize(Roles = RoleNames.Admin)]
    [Route("courses")]
    public async Task<ActionResult> CreateCourse(Course course)
    {
        await _courseService.CreateCourse(course);
        return Ok();
    }

    [HttpGet, Authorize]
    [Route("courses")]
    public async Task<ActionResult<IEnumerable<GetCourseModel>>> GetCourses([FromQuery] CourseFilter filter)
    {                      
        return Ok(await _courseService.GetCourses(filter));
    }

    [HttpGet, Authorize]
    [Route("user/courses")]
    public async Task<ActionResult<IEnumerable<GetCourseModel>>> GetUserCourses()
    {
        return Ok(await _courseService.GetUserCourses());
    }


    [HttpPut, Authorize]
    [Route("user/courses/{courseId}")]
    public async Task<ActionResult> AddCourse(AddCourseModel course, int courseId)
    {
        await _courseService.AddUserWithTopics(course, courseId);
        return NoContent();
    }

    [HttpGet, Authorize]
    [Route("courses/{courseId}")]
    public async Task<ActionResult<CourseWithFeaturedModel>> GetCourseWithFeaturedTopics(int courseId)
    {
        return Ok(await _courseService.GetWithFeaturedTopics(courseId));
    }

    [HttpPost, Authorize(Roles = RoleNames.Admin)]
    [Route("courses/{courseId}/topics")]
    public async Task<ActionResult> CreateTopic(int courseId, CreateTopicModel topic)
    {
        await _courseService.CreateTopic(courseId, topic);
        return Ok();
    }

    [HttpGet, Authorize]
    [Route("user/courses/{courseId}/topics")]
    public async Task<ActionResult<IEnumerable<TopicRespModel>>> GetTopics(int courseId, [FromQuery] TopicFilter filter)
    {
        return Ok(await _courseService.GetTopics(courseId, filter));
    }

    [HttpPut, Authorize]
    [Route("user/courses/{courseId}/topics/{topicId}")]
    public async Task<ActionResult> AddTopicToUser(int courseId, int topicId)
    {
        await _courseService.EnableTopicInCourse(courseId, topicId);
        return NoContent();
    }

    [HttpDelete, Authorize]
    [Route("user/courses/{courseId}/topics/{topicId}")]
    public async Task<ActionResult> RemoveTopicFromUser(int courseId, int topicId)
    {
        await _courseService.DisableTopicInCourse(courseId, topicId);
        return NoContent();
    }

    [HttpPut, Authorize]
    [Route("/user/courses/{courseId}/select-course")]
    public async Task<ActionResult> SelectCourse(int courseId)
    {
        await _courseService.SelectCourse(courseId);
        return NoContent();
    }
}