using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Relations;

namespace Eduriam.Data.Repositories.Contracts
{
    public interface ITopicRepository : IRepositoryBase<Topic>
    {
        public Task<IEnumerable<Topic>> GetOwn();
        public Task<bool> IsEnabled(long topicId);
        public Task<Topic?> GetWithCourse(long topicId);
        public Task<UserTopic> GetUserTopic(long topicId);
        public Task<IEnumerable<UserLesson>> GetUserLessons(long topicId);
        public Task<IEnumerable<UserTopic>> GetUserTopics(long topicId);
        Task AddToSelf(long topicId);

    }
}