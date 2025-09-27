using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Relations;

namespace Eduriam.Data.Repositories.Contracts;

public interface ITopicRepository : IRepositoryBase<Topic>
{
    Task<IEnumerable<Topic>> GetOwnAsync();
    Task<bool> IsEnabledAsync(int topicId);
    Task<Topic?> GetWithCourseAsync(int topicId);
    Task<UserTopic> GetUserTopicAsync(int topicId);
    Task<IEnumerable<UserLesson>> GetUserLessonsAsync(int topicId);
    Task<IEnumerable<UserTopic>> GetUserTopicsAsync(int topicId);
    Task AddToSelfAsync(int topicId);
    Task<IEnumerable<Topic>> GetTopicsFromCourseAsync(int courseId);
    Task<Topic> GetForUserAsync(int topicId);
    Task<bool> IsInCourseAsync(int topicId, int courseId);
    Task EnableOwnAsync(int topicId);
    Task DisableOwnAsync(int topicId);
}
