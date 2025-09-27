using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Relations;
using Eduriam.Data.Filters;

namespace Eduriam.Data.Repositories.Contracts;

public interface ICourseRepository : IRepositoryBase<Course>
{
    Task<IEnumerable<Course>> FindByFilterAsync(CourseFilter filter);
    Task<IEnumerable<Course>> GetOwnAsync();
    Task<Course> AddUserAsync(int courseId);
    Task<IEnumerable<Topic>> GetTopicsAsync(int courseId, TopicFilter filter);
    Task<IEnumerable<Topic>> GetTopicsAsync(int courseId);
    Task<IEnumerable<Lesson>> GetBuiltinLessonsAsync(int courseId);
    Task AddTopicAsync(int courseId, Topic topic);
    Task<bool> IsEnrolledAsync(int courseId);
    Task<Course?> GetWithFeaturedTopicsAsync(int courseId);
    Task<IEnumerable<Topic>> GetDefaultTopicsAsync(int courseId);
    Task<IEnumerable<User>> GetUsersWithTopicsAsync(int courseId);
    Task<IEnumerable<User>> GetUsersAsync(int courseId);
    Task<int> GetActiveLessonIdAsync(int courseId);
    Task<UserCourse> GetUserCourseAsync(int courseId);
    Task SelectCourseAsync(int courseId);
    Task InitLessonsInCourseAsync(int courseId);
    Task InitLessonItemsInCourseAsync(int courseId);
    Task InitTopicsInCourseAsync(int courseId);
}