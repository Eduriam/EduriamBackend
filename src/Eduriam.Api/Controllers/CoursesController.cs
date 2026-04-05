using Eduriam.Application.Models.Courses;
using Eduriam.Application.Models.Courses.Catalog;
using Eduriam.Application.Services;
using Eduriam.Data.Filters;
using Eduriam.Data.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

public class CoursesController(ICourseService courseService, ICourseCatalogService courseCatalogService) : BaseApiController
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<PagedResult<CourseCatalogItemModelBase>>> GetCourses([FromQuery] PaginationFilter filter)
    {
        var result = await courseCatalogService.GetCatalogAsync(filter);
        return Collection(result);
    }

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CourseCatalogItemModelBase>> GetCourseCatalogItem(int id, [FromQuery] CourseCatalogGetByIdQuery query)
    {
        var kind = string.Equals(query.Type, CourseCatalogJsonTypes.Course, StringComparison.OrdinalIgnoreCase)
            ? CourseCatalogItemKind.Course
            : CourseCatalogItemKind.LearningPath;
        var model = await courseCatalogService.GetByIdAsync(id, kind);
        return Single(model);
    }

    [HttpGet("{courseId:int}/chapters/{chapterId:int}")]
    public async Task<ActionResult<CourseChapterModel>> GetCourseChapter(int courseId, int chapterId)
    {
        var chapter = await courseService.GetCourseChapterAsync(courseId, chapterId);
        return Single(chapter);
    }
}
