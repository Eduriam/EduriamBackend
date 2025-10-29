using Eduriam.Application.Models.Courses;
using Eduriam.Data.Entities;
using Eduriam.Data.Filters;

namespace Eduriam.Application.Services;

public interface ICourseService
{
    Task CreateCourseAsync(Course createCourseModel);
    Task<IEnumerable<GetCourseModel>> GetCoursesAsync(CourseFilter filter);
    Task SelectCourseAsync(int courseId);
}