using Eduriam.Application.Models.Courses;
using Eduriam.Application.Models.Topics;
using Eduriam.Application.Services.Contracts;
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

    [HttpPost, Authorize(Roles = "ADMIN")]
    [Route("courses")]
    public ActionResult CreateCourse(Course course)
    {
        _courseService.CreateCourse(course);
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
    public async Task<ActionResult> AddCourse(AddCourseModel course, long courseId)
    {
        await _courseService.AddUserWithTopics(course, courseId);
        return NoContent();
    }

    [HttpGet, Authorize]
    [Route("courses/{courseId}")]
    public async Task<ActionResult<CourseWithFeaturedModel>> GetCourseWithFeaturedTopics(long courseId)
    {
        return Ok(await _courseService.GetWithFeaturedTopics(courseId));
    }

    [HttpPost, Authorize(Roles = "ADMIN")]
    [Route("courses/{courseId}/topics")]
    public async Task<ActionResult> CreateTopic(long courseId, CreateTopicModel topic)
    {
        await _courseService.CreateTopic(courseId, topic);
        return Ok();
    }

    [HttpGet, Authorize]
    [Route("user/courses/{courseId}/topics")]
    public async Task<ActionResult<IEnumerable<TopicRespModel>>> GetTopics(long courseId, [FromQuery] TopicFilter filter)
    {
        return Ok(await _courseService.GetTopics(courseId, filter));
    }

    [HttpPut, Authorize]
    [Route("user/courses/{courseId}/topics/{topicId}")]
    public async Task<ActionResult> AddTopicToUser(long courseId, long topicId)
    {
        await _courseService.EnableTopicInCourse(courseId, topicId);
        return NoContent();
    }

    [HttpDelete, Authorize]
    [Route("user/courses/{courseId}/topics/{topicId}")]
    public async Task<ActionResult> RemoveTopicFromUser(long courseId, long topicId)
    {
        await _courseService.DisableTopicInCourse(courseId, topicId);
        return NoContent();
    }

    [HttpPut, Authorize]
    [Route("/user/courses/{courseId}/select-course")]
    public async Task<ActionResult> SelectCourse(long courseId)
    {
        await _courseService.SelectCourse(courseId);
        return NoContent();
    }
}