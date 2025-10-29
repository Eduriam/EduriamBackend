using Eduriam.Data.Entities;
using Eduriam.Data.Filters;

namespace Eduriam.Data.Repositories.Contracts;

public interface ICourseRepository : IRepositoryBase<Course>
{
    Task<IEnumerable<Course>> FindByFilterAsync(CourseFilter filter);
    Task<bool> IsEnrolledAsync(int courseId);
    Task<int> GetActiveLessonIdAsync(int courseId);
    Task<UserCourse> GetUserCourseAsync(int courseId);
    Task SelectCourseAsync(int courseId);
    Task InitLessonsInCourseAsync(int courseId);
    Task InitLessonItemsInCourseAsync(int courseId);
}