using Eduriam.Application.Models.Courses;
using Eduriam.Data.Entities;
using Eduriam.Data.Filters;
using Eduriam.Data.Results;

namespace Eduriam.Application.Services;

public interface ICourseService
{
    Task<int> CreateCourseAsync(CreateCourseModel model);
    Task<PagedResult<GetCourseModel>> GetCoursesAsync(PaginationFilter filter);
    Task<Course?> GetCourseByIdAsync(int courseId);
    Task UpdateCourseAsync(int courseId, UpdateCourseModel model);
    Task DeleteCourseAsync(int courseId);
}
