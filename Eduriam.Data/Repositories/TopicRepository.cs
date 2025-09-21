using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Relations;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Identity;
using Eduriam.Data.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Repositories;


public class TopicRepository : RepositoryBase<Topic>, ITopicRepository
{
    private readonly IRoleGuard _roleGuard;

    public TopicRepository(AppDbContenxt dataContext, IRoleGuard roleGuard) : base(dataContext)
    {
        _roleGuard = roleGuard;
    }

    public async Task<UserTopic> GetUserTopic(int topicId)
    {
        var userId = _roleGuard.user.Id;
        var userTopic = await _dataContext.Set<UserTopic>().Include(ut => ut.Topic).FirstOrDefaultAsync(e => e.TopicId == topicId && e.UserId == userId);
        if (userTopic != null)
        {
            return userTopic;
        }
        else throw new InvalidIDException("Topic does not exist.");

    }


    public async Task<IEnumerable<UserTopic>> GetUserTopics(int topicId)
    {
        return await _dataContext.Set<UserTopic>().Include(ut => ut.Topic).Where(e => e.TopicId == topicId).ToListAsync();
    }


    public async Task<IEnumerable<Topic>> GetOwn()
    {
        return await FindByCondition(c => c.Users.Contains(_roleGuard.user));
    }

    public async Task<bool> IsEnabled(int topicId)
    {
        var topic = await _dataContext.Set<Topic>().Include(t => t.Users).FirstOrDefaultAsync(t => t.Id == topicId);
        {
            if (topic != null)
            {
                if (topic.Users.Contains(_roleGuard.user))
                {
                    var userTopic = await GetUserTopic(topicId);
                    return userTopic.IsEnabled;
                }
                else return false;
            }

            else throw new InvalidIDException("Topic does not exist.");
        }
    }

    public async Task<Topic?> GetWithCourse(int topicId)
    {
        return await _dataContext.Set<Topic>().Include(t => t.Course).FirstOrDefaultAsync(e => e.Id == topicId);
    }

    public async Task<IEnumerable<UserLesson>> GetUserLessons(int topicId)
    {
        var userId = _roleGuard.user.Id;
        var topic = await _dataContext.Set<Topic>().Include(t => t.Lessons).ThenInclude(l => l.UserLessons).FirstOrDefaultAsync(e => e.Id == topicId);
        if (topic != null)
        {
            return topic.Lessons.AsQueryable().SelectMany(l => l.UserLessons).Include(ul => ul.Lesson).Where(ul => ul.UserId == userId).ToList();

        }
        else throw new InvalidIDException("Topic does not exist.");

    }

    public async Task AddToSelf(int topicId)
    {
        var topic = await _dataContext.Set<Topic>().Include(t => t.Users).FirstOrDefaultAsync(t => t.Id == topicId);
        if (topic != null)
        {
            if (!topic.Users.Contains(_roleGuard.user))
                topic.Users.Add(_roleGuard.user);
        }

        else throw new InvalidIDException("Topic does not exist.");
    }

    public async Task<IEnumerable<Topic>> GetTopicsFromCourse(int courseId)
    {
        var userId = _roleGuard.user.Id;
        return await _dataContext.Set<Topic>().Where(t => t.CourseId == courseId && t.Users.Any(u => u.Id == userId)).ToListAsync();
    }

    public async Task<Topic> GetForUser(int topicId)
    {
        var userId = _roleGuard.user.Id;
        var topic = await _dataContext.Set<Topic>().Include(t => t.Users).FirstOrDefaultAsync(t => t.Id == topicId);
        if (topic != null)
        {
            if (topic.Users.Any(u => u.Id == userId))
            {
                return topic;
            }
            else throw new AccessDeniedException("You don't have access to this topic.");
        }
        else throw new InvalidIDException("Topic does not exist.");
    }

    public async Task<bool> IsInCourse(int topicId, int courseId)
    {
        var topic = await GetById(topicId);
        return topic?.CourseId == courseId;
    }

    public async Task EnableOwn(int topicId)
    {
        var userId = _roleGuard.user.Id;
        var userTopic = await _dataContext.Set<UserTopic>().FirstOrDefaultAsync(ut => ut.TopicId == topicId && ut.UserId == userId);
        if (userTopic != null)
        {
            userTopic.IsEnabled = true;
        }
        else throw new InvalidIDException("Topic does not exist or you don't have access to it.");
    }

    public async Task DisableOwn(int topicId)
    {
        var userId = _roleGuard.user.Id;
        var userTopic = await _dataContext.Set<UserTopic>().FirstOrDefaultAsync(ut => ut.TopicId == topicId && ut.UserId == userId);
        if (userTopic != null)
        {
            userTopic.IsEnabled = false;
        }
        else throw new InvalidIDException("Topic does not exist or you don't have access to it.");
    }
}
