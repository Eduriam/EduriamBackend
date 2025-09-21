using Eduriam.Data.Constants;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Enums;
using Eduriam.Data.Entities.Relations;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Filters;
using Eduriam.Data.Identity;
using Eduriam.Data.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Repositories;


public class LessonRepository(AppDbContenxt dataContext, IRoleGuard roleGuard) : RepositoryBase<Lesson>(dataContext), ILessonRepository
{
    public async Task<bool> AddLessonItem(int lessonId, LessonItem item)
    {
        var lesson = await GetWithItems(lessonId) ?? throw new InvalidIDException("Lesson does not exist.");

        if (lesson.LessonItems.Contains(item))
        {
            return false;
        }

        lesson.LessonItems.Add(item);
        lesson.ItemsTotal++;
        return true;

    }

    public async Task AddLessonItemWithOrder(int lessonId, LessonItem item, int? orderInLesson)
    {
        var lesson = await dataContext.Set<Lesson>()
            .Include(l => l.LessonItems)
            .FirstOrDefaultAsync(e => e.Id == lessonId);

        if (lesson == null)
            throw new InvalidIDException("Lesson does not exist.");

        if (!lesson.LessonItems.Contains(item))
        {
            lesson.ItemsTotal++;
            lesson.LessonItems.Add(item);
        }

        await dataContext.SaveChangesAsync();
        var lessonItemLesson = await dataContext.Set<LessonItemLesson>()
            .FirstOrDefaultAsync(e => e.LessonId == lesson.Id && e.LessonItemId == item.Id);

        if (lessonItemLesson == null)
            throw new MyBadException(null);
        
        lessonItemLesson.OrderInLesson = orderInLesson;
    }

    private async Task<Lesson?> GetWithTopics(int lessonId)
        => await dataContext.Set<Lesson>()
        .Include(l => l.Topics)
        .FirstOrDefaultAsync(e => e.Id == lessonId);

    public async Task AddTopic(int lessonId, Topic topic)
    {
        var lesson = await GetWithTopics(lessonId);
        if (lesson == null)
            throw new InvalidIDException("Lesson does not exist.");
        if (lesson.IsCustom)
            throw new InvalidIDException("This is a custom lesson.");
        if (lesson.CourseId != topic.CourseId)
            throw new CourseMismatchException("The topic and lesson belong to different course.");
        if (!lesson.Topics.Contains(topic))
        {
            lesson.Topics.Add(topic);
        }
    }

    public async Task RemoveTopic(int lessonId, Topic topic)
    {
        var lesson = await GetWithTopics(lessonId);
        if (lesson == null)
            throw new InvalidIDException("Lesson does not exist.");
        
        lesson.Topics.Remove(topic);
    }

    public async Task<IEnumerable<Lesson>> GetLessonsFromCourse(int courseId, LessonFilter filter)
    {
        var lessons = await dataContext.Set<Lesson>()
            .Include(l => l.Author)
            .Where(l => l.CourseId == courseId
                && (filter.Type == null || filter.Type == l.Type)
                && (filter.Level == null || filter.Level == l.Level)
                && (filter.SearchName == null || l.Name != null && l.Name.Contains(filter.SearchName)))
            .ToListAsync();

        if (filter.Favorite != null)
        {
            var filteredLessons = new List<Lesson>();
            foreach (var lesson in lessons)
            {
                var isFavorite = await IsFavorite(lesson.Id);
                if (filter.Favorite == isFavorite)
                {
                    filteredLessons.Add(lesson);
                }
            }
            lessons = filteredLessons;
        }
        if (filter.Visible != null)
        {
            var filteredLessons = new List<Lesson>();
            foreach (var lesson in lessons)
            {
                var isVisible = await IsVisibleToSelf(lesson.Id);
                if (filter.Visible == isVisible)
                {
                    filteredLessons.Add(lesson);
                }
            }
            lessons = filteredLessons;
        }

        if (filter.Custom != null)
        {
            if (filter.Custom == false)
                return lessons.Where(l => !l.IsCustom).ToList();

            return lessons.Where(l => l.IsCustom && l.AuthorId == roleGuard.user.Id).ToList();
        }

        return lessons.Where(l => !l.IsCustom || l.IsCustom && l.AuthorId == roleGuard.user.Id).ToList();
    }

    public async Task<IEnumerable<Lesson>> GetBuiltInLessonsFromCourseOrdered(int courseId, StudyMapFilter filter)
    {
        var lessons = dataContext.Set<UserLesson>()
            .Where(ul => ul.UserId == roleGuard.user.Id && ul.IsVisible)
            .Select(ul => ul.Lesson)
            .Where(l => l.CourseId == courseId && !l.IsCustom
                && (filter.Level == null || filter.Level == l.Level));

        if (filter.Page != null && filter.Page > 0 && filter.Limit != null && filter.Limit > 0)
        {
            var skip = (filter.Page.Value - 1) * filter.Limit.Value;
            lessons = lessons.OrderBy(l => l.OrderOnMap).Skip(skip).Take(filter.Limit.Value);
        }
        return await lessons.OrderBy(l => l.OrderOnMap).ToListAsync();

    }

    public async Task<Lesson> GetForUser(int lessonId)
    {
        var lesson = await dataContext.Set<Lesson>()
            .Include(l => l.LessonItems)
            .Include(l => l.Author)
            .FirstOrDefaultAsync(l => l.Id == lessonId)
                ?? throw new InvalidIDException("Lesson does not exist.");

        if (lesson.IsCustom && lesson.AuthorId!= roleGuard.user.Id)
            throw new AccessDeniedException("You are not allowed to access this lesson.");

        return lesson;
    }

    public async Task<bool> IsFavorite(int lessonId)
    {
        var userLesson = await dataContext.Set<UserLesson>()
            .FirstOrDefaultAsync(e => e.LessonId == lessonId && e.UserId == roleGuard.user.Id)
                ?? throw new InvalidIDException("Lesson does not exist or is not available for this user.");
        return userLesson.IsFavorite;
    }

    public async Task<bool> IsVisibleToSelf(int lessonId)
    {
        var userLesson = await dataContext.Set<UserLesson>()
            .FirstOrDefaultAsync(e => e.LessonId == lessonId && e.UserId == roleGuard.user.Id)
                ?? throw new InvalidIDException("Lesson does not exist or is not available for this user.");
        return userLesson.IsVisible;
    }

    public async Task<bool> IsVisible(int userId, int lessonId)
    {
        var userLesson = await dataContext.Set<UserLesson>()
            .FirstOrDefaultAsync(e => e.LessonId == lessonId && e.UserId == userId)
            ?? throw new InvalidIDException("Lesson does not exist or is not available for this user.");
        
        return userLesson.IsVisible;
    }

    public async Task<IEnumerable<UserTopic>> GetUserTopics(int lessonId)
    {
        var lesson = await dataContext.Set<Lesson>()
            .Include(l => l.Topics)
            .ThenInclude(t => t.UserTopics)
            .FirstOrDefaultAsync(e => e.Id == lessonId)
                ?? throw new InvalidIDException("Lesson does not exist.");
        
        return lesson.Topics.AsQueryable()
            .SelectMany(t => t.UserTopics)
            .Include(ut => ut.Topic)
            .Where(ut => ut.UserId == roleGuard.user.Id)
            .ToList();
    }

    public async Task<bool> EnableOwn(int lessonId)
    {
        var userLesson = await dataContext.Set<UserLesson>()
            .FirstOrDefaultAsync(e => e.LessonId == lessonId && e.UserId == roleGuard.user.Id)
            ?? throw new InvalidIDException("Lesson could not be found.");
        
        if (userLesson.IsVisible)
        {
            return false;
        }

        userLesson.IsVisible = true;
        return true;
    }

    public async Task<bool> EnableLesson(int userId, int lessonId)
    {
        var userLesson = await dataContext.Set<UserLesson>()
            .FirstOrDefaultAsync(e => e.LessonId == lessonId && e.UserId == userId)
                ?? throw new InvalidIDException("Lesson could not be found.");

        if (userLesson.IsVisible)
        {
            return false;
        }

        userLesson.IsVisible = true;
        return true;
    }

    public async Task<bool> DisableOwn(int lessonId)
    {
        var userLesson = await dataContext.Set<UserLesson>().FirstOrDefaultAsync(e => e.LessonId == lessonId && e.UserId == roleGuard.user.Id)
            ?? throw new InvalidIDException("Lesson could not be found.");
        
        if (!userLesson.IsVisible)
        {
            return false;
        }
        userLesson.IsVisible = false;
        
        return true;
    }

    public async Task<LessonFeedback?> GetFeedback(int lessonId)
    {
        var userLesson = await dataContext.Set<UserLesson>()
            .Include(ul => ul.Feedback)
            .FirstOrDefaultAsync(e => e.LessonId == lessonId && e.UserId == roleGuard.user.Id)
                ?? throw new InvalidIDException("Lesson does not exist or is not available for this user.");
        
        return userLesson.Feedback;
    }

    public async Task AddFeedback(int lessonId, LessonFeedback feedback)
    {
        var userLesson = await dataContext.Set<UserLesson>()
            .Include(ul => ul.Feedback)
            .FirstOrDefaultAsync(e => e.LessonId == lessonId && e.UserId == roleGuard.user.Id)
                ?? throw new InvalidIDException("Lesson does not exist or is not available for this user.");
        
        userLesson.Feedback = feedback;
    }

    public async Task SetFavorite(int lessonId, bool favorite)
    {
        var userLesson = await dataContext.Set<UserLesson>()
            .FirstOrDefaultAsync(e => e.LessonId == lessonId && e.UserId == roleGuard.user.Id)
            ?? throw new InvalidIDException("Lesson could not be found.");
        
        userLesson.IsFavorite = favorite;
    }

    public async Task DeleteCustom(int lessonId)
    {
        var lesson = await GetById(lessonId) ?? throw new InvalidIDException("Lesson does not exist.");

        if (!lesson.IsCustom || lesson.AuthorId != roleGuard.user.Id)
            throw new AccessDeniedException("You are not allowed to delete this lesson.");

        Remove(lesson);
    }

    public async Task AddToSelf(int lessonId)
    {
        var lesson = await dataContext.Set<Lesson>()
            .Include(l => l.Users)
            .Include(l => l.LessonItems)
            .ThenInclude(l => l.Users)
            .FirstOrDefaultAsync(l => l.Id == lessonId)
                ?? throw new InvalidIDException("Lesson does not exist.");

        if (!lesson.Users.Contains(roleGuard.user))
            lesson.Users.Add(roleGuard.user);

        foreach (var item in lesson.LessonItems)
        {
            if (!item.Users.Contains(roleGuard.user))
                item.Users.Add(roleGuard.user);
        }
    }

    public async Task AddToUser(int lessonId, User user)
    {
        var lesson = await dataContext.Set<Lesson>()
            .Include(l => l.Users)
            .Include(l => l.LessonItems)
            .ThenInclude(l => l.Users)
            .FirstOrDefaultAsync(l => l.Id == lessonId)
                ?? throw new InvalidIDException("Lesson does not exist.");
        
        if (!lesson.Users.Contains(user))
            lesson.Users.Add(user);
        
        foreach (var item in lesson.LessonItems)
        {
            if (!item.Users.Contains(user))
                item.Users.Add(user);
        }
    }

    public async Task<bool> UserHasAccess(int lessonId)
    {
        var lesson = await dataContext.Set<Lesson>().FirstOrDefaultAsync(l => l.Id == lessonId)
            ?? throw new InvalidIDException("Lesson does not exist.");
        
        if (!roleGuard.roles.Contains(RoleNames.PremiumUser) && lesson.Level >= LessonLevel.C1)
        {
            return false;
        }

        return !lesson.IsCustom || lesson.AuthorId == roleGuard.user.Id;
    }

    public async Task<IEnumerable<User>> GetUsers(int lessonId)
        => await dataContext.Set<Lesson>()
            .Where(e => e.Id == lessonId)
            .Include(c => c.Users)
            .SelectMany(c => c.Users)
            .ToListAsync();

    public async Task<UserLesson> GetUserLesson(int lessonId)
        => await dataContext.Set<UserLesson>()
            .Where(e => e.LessonId == lessonId && e.UserId == roleGuard.user.Id)
            .FirstOrDefaultAsync()
                ?? throw new InvalidIDException("Lesson does not exist.");

    public async Task<Lesson> GetWithItems(int lessonId)
        => await dataContext.Set<Lesson>()
            .Include(l => l.LessonItems)
            .FirstOrDefaultAsync(e => e.Id == lessonId)
                ?? throw new InvalidIDException("Lesson does not exist.");

    public async Task<bool> RemoveWord(int lessonId, Word item)
    {
        var lesson = await GetWithItems(lessonId) ?? throw new InvalidIDException("Lesson does not exist.");

        if (lesson.LessonItems.Remove(item))
        {
            lesson.ItemsTotal--;
            return true;
        }

        return false;
    }

    public async Task<Lesson?> GetFirstInCourseByLevel(int courseId, LessonLevel level)
        => await dataContext.Set<Lesson>()
            .Where(l => l.CourseId == courseId && l.Level == level)
            .OrderBy(l => l.OrderOnMap)
            .FirstOrDefaultAsync();
}
