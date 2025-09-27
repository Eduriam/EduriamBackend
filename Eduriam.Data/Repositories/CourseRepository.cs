using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Relations;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Filters;
using Eduriam.Data.Identity;
using Eduriam.Data.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Repositories;


public class CourseRepository(AppDbContenxt dataContext, IRoleGuard roleGuard) : RepositoryBase<Course>(dataContext), ICourseRepository
{
    private async Task<Course?> GetWithTopicsAsync(int courseId)
        => await _dbContext.Set<Course>()
            .Include(c => c.Topics)
            .FirstOrDefaultAsync(e => e.Id == courseId);

    private async Task<Course?> GetWithUsersAsync(int courseId)
        => await _dbContext.Set<Course>()
            .Include(c => c.Users)
            .FirstOrDefaultAsync(e => e.Id == courseId);

    public async Task<IEnumerable<Course>> FindByFilterAsync(CourseFilter filter)
    {
        if (filter.Language1 != null && filter.Language2 != null)
            return await FindByConditionAsync(c => c.Language1 == filter.Language1 && c.Language2 == filter.Language2);
        if (filter.Language1 != null)
            return await FindByConditionAsync(c => c.Language1 == filter.Language1);
        if (filter.Language2 != null)
            return await FindByConditionAsync(c => c.Language2 == filter.Language2);

        return await GetAllAsync();
    }

    public async Task<IEnumerable<Course>> GetOwnAsync()
        => await FindByConditionAsync(c => c.Users.Contains(roleGuard.User));

    public async Task<Course?> GetWithFeaturedTopicsAsync(int courseId)
        => await _dbContext.Set<Course>().Include(c => c.Topics.Where(t => t.IsFeatured))
            .FirstOrDefaultAsync(e => e.Id == courseId);

    public async Task<Course> AddUserAsync(int courseId)
    {
        var course = await GetWithUsersAsync(courseId) ?? throw new InvalidIdException("Course does not exist.");
        
        if (!course.Users.Contains(roleGuard.User))
            course.Users.Add(roleGuard.User);
        
        return course;

    }

    public async Task<bool> IsEnrolledAsync(int courseId)
    {
        var course = await GetWithUsersAsync(courseId) ?? throw new InvalidIdException("Course does not exist.");

        return course.Users.Contains(roleGuard.User);
    }

    public async Task AddTopicAsync(int courseId, Topic topic)
    {
        var course = await GetWithTopicsAsync(courseId) ?? throw new InvalidIdException("Course does not exist.");
        
        if (!course.Topics.Contains(topic))
        {
            course.Topics.Add(topic);
        }
    }

    public async Task<IEnumerable<Topic>> GetTopicsAsync(int courseId, TopicFilter filter)
    {
        var course = await GetWithTopicsAsync(courseId) ?? throw new InvalidIdException("Course does not exist.");
        var topics = course.Topics;

        if (filter.IsFeatured != null && filter.Category != null)
            return topics.AsQueryable().Where(c => c.IsFeatured == filter.IsFeatured && c.Category == filter.Category);
        if (filter.IsFeatured != null)
            return topics.AsQueryable().Where(c => c.IsFeatured == filter.IsFeatured);
        if (filter.Category != null)
            return topics.AsQueryable().Where(c => c.Category == filter.Category);

        return topics;
    }

    public async Task<IEnumerable<Topic>> GetTopicsAsync(int courseId)
        => await _dbContext.Set<Course>().Include(c => c.Topics)
            .Where(e => e.Id == courseId)
            .SelectMany(c => c.Topics)
            .ToListAsync();

    public async Task<IEnumerable<Lesson>> GetBuiltinLessonsAsync(int courseId)
        => await _dbContext.Set<Course>().Include(c => c.Lessons)
            .Where(e => e.Id == courseId)
            .SelectMany(c => c.Lessons)
            .Where(l => !l.IsCustom)
            .ToListAsync();

    public async Task<IEnumerable<Topic>> GetDefaultTopicsAsync(int courseId)
    {
        var course = await GetWithTopicsAsync(courseId) ?? throw new InvalidIdException("Course does not exist.");
        return course.Topics.Where(t => t.IsDefault);
    }

    public async Task<IEnumerable<User>> GetUsersWithTopicsAsync(int courseId)
        => await _dbContext.Set<Course>().Where(e => e.Id == courseId)
            .Include(c => c.Users)
            .ThenInclude(u => u.Topics)
            .SelectMany(c => c.Users)
            .ToListAsync();

    public async Task<IEnumerable<User>> GetUsersAsync(int courseId)
        => await _dbContext.Set<Course>().Where(e => e.Id == courseId)
            .Include(c => c.Users)
            .SelectMany(c => c.Users)
            .ToListAsync();

    public async Task<int> GetActiveLessonIdAsync(int courseId)
    {
        var userId = roleGuard.User.Id;
        var userCourse = await GetUserCourseAsync(courseId);

        var lessons = await _dbContext.Set<Lesson>()
            .Where(l => !l.IsCustom && l.CourseId == courseId)
            .OrderBy(l => l.OrderOnMap)
            .ToListAsync();

        var startPosition = -1;
        if (userCourse.SelectedLesson != null)
        {
            startPosition = lessons.Select((value, idx) => new { Value = value, Index = idx })
                .FirstOrDefault(l => l.Value.Id == userCourse.SelectedLessonId)?.Index ?? -1;
        }
        lessons = lessons.Skip(startPosition).ToList();

        if (!roleGuard.Roles.Contains("PREMIUM_USER"))
        {
            lessons = lessons.Where(l => l.Level < Entities.Enums.LessonLevel.C1).ToList();
        }

        var visibleUnlearnedLessons = await _dbContext.Set<UserLesson>()
            .Where(ul => ul.UserId == userId && ul.IsVisible && !ul.IsLearned)
            .Select(ul => ul.Lesson)
            .Where(l => !l.IsCustom && l.CourseId == courseId)
            .ToListAsync();

        var availableLessons = lessons.Intersect(visibleUnlearnedLessons)
            .ToList();

        availableLessons = availableLessons.OrderBy(l => l.OrderOnMap)
            .ToList();

        var currentLesson = availableLessons.FirstOrDefault()
            ?? throw new MyBadException("No visible lesson on the study map was found.");
        
        return currentLesson.Id;
    }

    public async Task<UserCourse> GetUserCourseAsync(int courseId)
    {
        var userCourse = await _dbContext.Set<UserCourse>().Include(uc => uc.SelectedLesson)
            .FirstOrDefaultAsync(e => e.CourseId == courseId && e.UserId == roleGuard.User.Id)
                ?? throw new InvalidIdException("Course does not exist.");

        return userCourse;
    }

    public async Task SelectCourseAsync(int courseId)
    {
        var course = await GetByIdAsync(courseId) ?? throw new InvalidIdException("Course does not exist.");
        
        var user = await _dbContext.Set<User>().Include(u => u.SelectedCourse)
            .FirstAsync(u => u.Id == roleGuard.User.Id);

        user.SelectedCourse = course;
    }

    public async Task InitLessonsInCourseAsync(int courseId)
    {
        var lessons = await _dbContext.Set<Lesson>()
            .Where(l => l.CourseId == courseId)
            .ToListAsync();
        var userId = roleGuard.User.Id;
        
        foreach (var lesson in lessons)
        {
            var userLesson = await _dbContext.Set<UserLesson>()
                .FirstOrDefaultAsync(ul => ul.LessonId == lesson.Id && ul.UserId == userId);
            if (userLesson is null)
            {
                _dbContext.Set<UserLesson>().Add(new UserLesson 
                { 
                    LessonId = lesson.Id, 
                    UserId = userId, 
                    IsVisible = !lesson.IsCustom,
                    IsLearned = false,
                    ItemsDone = 0
                });
            }
        }
    }

    public async Task InitLessonItemsInCourseAsync(int courseId)
    {
        var lessonItemIds = await _dbContext.Set<LessonItem>()
            .Where(li => li.Lessons.Any(l => l.CourseId == courseId))
            .Select(li => li.Id)
            .ToListAsync();
        var userId = roleGuard.User.Id;

        foreach (var itemId in lessonItemIds)
        {
            var userLessonItem = await _dbContext.Set<UserLessonItem>()
                .FirstOrDefaultAsync(uli => uli.LessonItemId == itemId && uli.UserId == userId);
            if (userLessonItem == null)
            {
                _dbContext.Set<UserLessonItem>().Add(new UserLessonItem
                {
                    LessonItemId = itemId,
                    UserId = userId,
                    ItemState = Entities.Enums.LessonItemState.New,
                    Easiness = 2.5,
                    Interval = 0,
                    Repetitions = 0,
                    IsFavorite = false
                });
            }
        }
    }

    public async Task InitTopicsInCourseAsync(int courseId)
    {
        var topics = await _dbContext.Set<Topic>().Where(t => t.CourseId == courseId).ToListAsync();
        var userId = roleGuard.User.Id;
        
        foreach (var topic in topics)
        {
            var userTopic = await _dbContext.Set<UserTopic>()
                .FirstOrDefaultAsync(ut => ut.TopicId == topic.Id && ut.UserId == userId);

            if (userTopic == null)
            {
                _dbContext.Set<UserTopic>().Add(new UserTopic 
                { 
                    TopicId = topic.Id, 
                    UserId = userId,
                    IsEnabled = topic.IsDefault,
                    LessonsActive = 0
                });
            }
        }
    }
}
