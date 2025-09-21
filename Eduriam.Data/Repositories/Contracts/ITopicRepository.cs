using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Relations;

namespace Eduriam.Data.Repositories.Contracts;

public interface ITopicRepository : IRepositoryBase<Topic>
{
    public Task<IEnumerable<Topic>> GetOwn();
    public Task<bool> IsEnabled(int topicId);
    public Task<Topic?> GetWithCourse(int topicId);
    public Task<UserTopic> GetUserTopic(int topicId);
    public Task<IEnumerable<UserLesson>> GetUserLessons(int topicId);
    public Task<IEnumerable<UserTopic>> GetUserTopics(int topicId);
    Task AddToSelf(int topicId);

}