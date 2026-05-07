using Eduriam.Application.Models.Courses;
using Eduriam.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

public class CoursesController(ICourseService courseService) : BaseApiController
{
    [HttpGet("{courseId:int}/chapters/{chapterId:int}")]
    public async Task<ActionResult<CourseChapterModel>> GetCourseChapter(int courseId, int chapterId)
    {
        var chapter = await courseService.GetCourseChapterAsync(courseId, chapterId);
        return Single(chapter);
    }
}
