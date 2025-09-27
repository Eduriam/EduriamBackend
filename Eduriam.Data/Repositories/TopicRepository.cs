using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Relations;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Identity;
using Eduriam.Data.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Repositories;

public class TopicRepository(AppDbContenxt dataContext, IRoleGuard roleGuard) : RepositoryBase<Topic>(dataContext), ITopicRepository
{
    public async Task<UserTopic> GetUserTopicAsync(int topicId)
    {
        var userTopic = await _dbContext.Set<UserTopic>()
            .Include(ut => ut.Topic)
            .FirstOrDefaultAsync(e => e.TopicId == topicId && e.UserId == roleGuard.User.Id);

        return userTopic ?? throw new InvalidIdException("Topic does not exist.");
    }

    public async Task<IEnumerable<UserTopic>> GetUserTopicsAsync(int topicId)
        => await _dbContext.Set<UserTopic>()
            .Include(ut => ut.Topic)
            .Where(e => e.TopicId == topicId)
            .ToListAsync();

    public async Task<IEnumerable<Topic>> GetOwnAsync()
        => await FindByConditionAsync(c => c.Users.Contains(roleGuard.User));

    public async Task<bool> IsEnabledAsync(int topicId)
    {
        var topic = await _dbContext.Set<Topic>()
            .Include(t => t.Users)
            .FirstOrDefaultAsync(t => t.Id == topicId)
                ?? throw new InvalidIdException("Topic does not exist.");
        
        if (!topic.Users.Contains(roleGuard.User))
            return false;

        var userTopic = await GetUserTopicAsync(topicId);
        return userTopic.IsEnabled;
    }

    public async Task<Topic?> GetWithCourseAsync(int topicId)
        => await _dbContext.Set<Topic>()
            .Include(t => t.Course)
            .FirstOrDefaultAsync(e => e.Id == topicId);

    public async Task<IEnumerable<UserLesson>> GetUserLessonsAsync(int topicId)
    {
        var topic = await _dbContext.Set<Topic>()
            .Include(t => t.Lessons)
            .ThenInclude(l => l.UserLessons)
            .FirstOrDefaultAsync(e => e.Id == topicId)
                ?? throw new InvalidIdException("Topic does not exist.");

        return topic.Lessons.AsQueryable()
            .SelectMany(l => l.UserLessons)
            .Include(ul => ul.Lesson)
            .Where(ul => ul.UserId == roleGuard.User.Id)
            .ToList();
    }

    public async Task AddToSelfAsync(int topicId)
    {
        var topic = await _dbContext.Set<Topic>()
            .Include(t => t.Users)
            .FirstOrDefaultAsync(t => t.Id == topicId)
                ?? throw new InvalidIdException("Topic does not exist.");

        if (!topic.Users.Contains(roleGuard.User))
            topic.Users.Add(roleGuard.User);
    }

    public async Task<IEnumerable<Topic>> GetTopicsFromCourseAsync(int courseId)
        => await _dbContext.Set<Topic>()
            .Where(t => t.CourseId == courseId && t.Users.Any(u => u.Id == roleGuard.User.Id))
            .ToListAsync();

    public async Task<Topic> GetForUserAsync(int topicId)
    {
        var topic = await _dbContext.Set<Topic>()
            .Include(t => t.Users)
            .FirstOrDefaultAsync(t => t.Id == topicId)
                ?? throw new InvalidIdException("Topic does not exist.");

        if (!topic.Users.Any(u => u.Id == roleGuard.User.Id))
            throw new AccessDeniedException("You don't have access to this topic.");

        return topic;
    }

    public async Task<bool> IsInCourseAsync(int topicId, int courseId)
    {
        var topic = await GetByIdAsync(topicId);
        return topic?.CourseId == courseId;
    }

    public async Task EnableOwnAsync(int topicId)
    {
        var userTopic = await _dbContext.Set<UserTopic>()
            .FirstOrDefaultAsync(ut => ut.TopicId == topicId && ut.UserId == roleGuard.User.Id)
                ?? throw new InvalidIdException("Topic does not exist or you don't have access to it.");

        userTopic.IsEnabled = true;
    }

    public async Task DisableOwnAsync(int topicId)
    {
        var userTopic = await _dbContext.Set<UserTopic>()
            .FirstOrDefaultAsync(ut => ut.TopicId == topicId && ut.UserId == roleGuard.User.Id)
                ?? throw new InvalidIdException("Topic does not exist or you don't have access to it.");

        userTopic.IsEnabled = false;
    }
}
