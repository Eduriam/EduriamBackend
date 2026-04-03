using Eduriam.Application.Models.Courses;
using Eduriam.Data.Entities;
using Eduriam.Data.Filters;
using Eduriam.Data.Results;

namespace Eduriam.Application.Services;

public interface ICourseService
{
    Task<int> CreateCourseAsync(CourseCreateModel model);
    Task<PagedResult<GetCourseModel>> GetCoursesAsync(PaginationFilter filter);
    Task<PagedResult<GetCourseModel>> GetRecommendedCoursesAsync(PaginationFilter filter);
    Task<Course?> GetCourseByIdAsync(int courseId);
    Task<CourseChapterModel> GetCourseChapterAsync(int courseId, int chapterId);
    Task UpdateCourseAsync(int courseId, CourseUpdateModel model);
    Task DeleteCourseAsync(int courseId);
}
