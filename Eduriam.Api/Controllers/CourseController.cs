using Eduriam.Application.Models.Courses;
using Eduriam.Application.Models.Topics;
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

    [HttpGet, Authorize]
    public async Task<ActionResult<IEnumerable<GetCourseModel>>> GetCourses([FromQuery] CourseFilter filter)
    {                      
        return Ok(await courseService.GetCoursesAsync(filter));
    }

    [HttpGet("my-courses"), Authorize]
    public async Task<ActionResult<IEnumerable<GetCourseModel>>> GetUserCourses()
    {
        return Ok(await courseService.GetUserCoursesAsync());
    }

    [HttpPut("{courseId}/enroll"), Authorize]
    public async Task<ActionResult> AddCourse(AddCourseModel course, int courseId)
    {
        await courseService.AddUserWithTopicsAsync(course, courseId);
        return NoContent();
    }

    [HttpGet("{courseId}"), Authorize]
    public async Task<ActionResult<CourseWithFeaturedModel>> GetCourseWithFeaturedTopics(int courseId)
    {
        return Ok(await courseService.GetWithFeaturedTopicsAsync(courseId));
    }

    [HttpPost("{courseId}/topics"), Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult> CreateTopic(int courseId, CreateTopicModel topic)
    {
        await courseService.CreateTopicAsync(courseId, topic);
        return Ok();
    }

    [HttpGet("{courseId}/my-topics"), Authorize]
    public async Task<ActionResult<IEnumerable<TopicRespModel>>> GetTopics(int courseId, [FromQuery] TopicFilter filter)
    {
        return Ok(await courseService.GetTopicsAsync(courseId, filter));
    }

    [HttpPut("{courseId}/topics/{topicId}/enable"), Authorize]
    public async Task<ActionResult> AddTopicToUser(int courseId, int topicId)
    {
        await courseService.EnableTopicInCourseAsync(courseId, topicId);
        return NoContent();
    }

    [HttpDelete("{courseId}/topics/{topicId}/enable"), Authorize]
    public async Task<ActionResult> RemoveTopicFromUser(int courseId, int topicId)
    {
        await courseService.DisableTopicInCourseAsync(courseId, topicId);
        return NoContent();
    }

    [HttpPut("{courseId}/select"), Authorize]
    public async Task<ActionResult> SelectCourse(int courseId)
    {
        await courseService.SelectCourseAsync(courseId);
        return NoContent();
    }
}