using Eduriam.Application.Models.Courses;
using Eduriam.Data.Entities;
using Eduriam.Data.Filters;

namespace Eduriam.Application.Services;

public interface ICourseService
{
    Task<int> CreateCourseAsync(CreateCourseModel model);
    Task<IEnumerable<GetCourseModel>> GetCoursesAsync(CourseFilter filter);
    Task<Course?> GetCourseByIdAsync(int courseId);
    Task UpdateCourseAsync(int courseId, UpdateCourseModel model);
    Task DeleteCourseAsync(int courseId);
}
