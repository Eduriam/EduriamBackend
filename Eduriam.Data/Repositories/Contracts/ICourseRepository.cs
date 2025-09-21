using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Relations;
using Eduriam.Data.Filters;

namespace Eduriam.Data.Repositories.Contracts;

public interface ICourseRepository : IRepositoryBase<Course>
{
    public Task<IEnumerable<Course>> FindByFilter(CourseFilter filter);
    public Task<IEnumerable<Course>> GetOwn();
    public Task<Course> AddUser(int courseId);
    public Task<IEnumerable<Topic>> GetTopics(int courseId, TopicFilter filter);
    public Task<IEnumerable<Topic>> GetTopics(int courseId);
    public Task<IEnumerable<Lesson>> GetBuiltinLessons(int courseId);

    public Task AddTopic(int courseId, Topic topic);
    public Task<bool> IsEnrolled(int courseId);
    public Task<Course?> GetWithFeaturedTopics(int courseId);
    Task<IEnumerable<Topic>> GetDefaultTopics(int courseId);
    public Task<IEnumerable<User>> GetUsersWithTopics(int courseId);
    public Task<IEnumerable<User>> GetUsers(int courseId);
    public Task<int> GetActiveLessonId(int courseId);
    Task<UserCourse> GetUserCourse(int courseId);
    Task SelectCourse(int courseId);
}