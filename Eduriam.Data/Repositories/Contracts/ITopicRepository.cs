using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Relations;

namespace Eduriam.Data.Repositories.Contracts;

public interface ITopicRepository : IRepositoryBase<Topic>
{
    Task<IEnumerable<Topic>> GetOwn();
    Task<bool> IsEnabled(int topicId);
    Task<Topic?> GetWithCourse(int topicId);
    Task<UserTopic> GetUserTopic(int topicId);
    Task<IEnumerable<UserLesson>> GetUserLessons(int topicId);
    Task<IEnumerable<UserTopic>> GetUserTopics(int topicId);
    Task AddToSelf(int topicId);
}
