using Eduriam.Application.Models.Courses.Catalog;
using Eduriam.Application.Services;
using Eduriam.Data.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

public class CoursesController(ICourseService courseService, ICourseCatalogService courseCatalogService) : BaseApiController
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetCourses([FromQuery] PaginationFilter filter)
    {
        var result = await courseCatalogService.GetCatalogAsync(filter);
        return Collection(result);
    }

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetCourseCatalogItem(int id, [FromQuery] CourseCatalogGetByIdQuery query)
    {
        var kind = string.Equals(query.Type, CourseCatalogJsonTypes.Course, StringComparison.OrdinalIgnoreCase)
            ? CourseCatalogItemKind.Course
            : CourseCatalogItemKind.LearningPath;
        var model = await courseCatalogService.GetByIdAsync(id, kind);
        return Single(model);
    }

    [HttpGet("{courseId:int}/chapters/{chapterId:int}")]
    public async Task<IActionResult> GetCourseChapter(int courseId, int chapterId)
    {
        var chapter = await courseService.GetCourseChapterAsync(courseId, chapterId);
        return Single(chapter);
    }
}
