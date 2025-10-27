using Eduriam.Application.Models.Courses;
using Eduriam.Data.Entities;
using Eduriam.Data.Filters;

namespace Eduriam.Application.Services.Contracts;

public interface ICourseService
{
    Task CreateCourseAsync(Course createCourseModel);
    Task<IEnumerable<GetCourseModel>> GetCoursesAsync(CourseFilter filter);
    Task<IEnumerable<GetCourseModel>> GetUserCoursesAsync();
    Task AddUserWithTopicsAsync(AddCourseModel courseModel, int courseId);
    Task SelectCourseAsync(int courseId);
}