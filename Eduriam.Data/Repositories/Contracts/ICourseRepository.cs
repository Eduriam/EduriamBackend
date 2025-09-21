using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Relations;
using Eduriam.Data.Filters;

namespace Eduriam.Data.Repositories.Contracts;

public interface ICourseRepository : IRepositoryBase<Course>
{
    Task<IEnumerable<Course>> FindByFilter(CourseFilter filter);
    Task<IEnumerable<Course>> GetOwn();
    Task<Course> AddUser(int courseId);
    Task<IEnumerable<Topic>> GetTopics(int courseId, TopicFilter filter);
    Task<IEnumerable<Topic>> GetTopics(int courseId);
    Task<IEnumerable<Lesson>> GetBuiltinLessons(int courseId);
    Task AddTopic(int courseId, Topic topic);
    Task<bool> IsEnrolled(int courseId);
    Task<Course?> GetWithFeaturedTopics(int courseId);
    Task<IEnumerable<Topic>> GetDefaultTopics(int courseId);
    Task<IEnumerable<User>> GetUsersWithTopics(int courseId);
    Task<IEnumerable<User>> GetUsers(int courseId);
    Task<int> GetActiveLessonId(int courseId);
    Task<UserCourse> GetUserCourse(int courseId);
    Task SelectCourse(int courseId);
    Task InitLessonsInCourse(int courseId);
    Task InitLessonItemsInCourse(int courseId);
    Task InitTopicsInCourse(int courseId);
    Task RemoveUser(int courseId);
}