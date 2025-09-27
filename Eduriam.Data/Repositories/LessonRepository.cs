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
    public async Task<bool> AddLessonItemAsync(int lessonId, LessonItem item)
    {
        var lesson = await GetWithItemsAsync(lessonId) ?? throw new InvalidIdException("Lesson does not exist.");

        if (lesson.LessonItems.Contains(item))
        {
            return false;
        }

        lesson.LessonItems.Add(item);
        lesson.ItemsTotal++;
        return true;

    }

    public async Task AddLessonItemWithOrderAsync(int lessonId, LessonItem item, int? orderInLesson)
    {
        var lesson = await _dbContext.Set<Lesson>()
            .Include(l => l.LessonItems)
            .FirstOrDefaultAsync(e => e.Id == lessonId)
                ?? throw new InvalidIdException("Lesson does not exist.");

        if (!lesson.LessonItems.Contains(item))
        {
            lesson.ItemsTotal++;
            lesson.LessonItems.Add(item);
        }

        await _dbContext.SaveChangesAsync();
        var lessonItemLesson = await _dbContext.Set<LessonItemLesson>()
            .FirstOrDefaultAsync(e => e.LessonId == lesson.Id && e.LessonItemId == item.Id);

        if (lessonItemLesson == null)
            throw new MyBadException(null);
        
        lessonItemLesson.OrderInLesson = orderInLesson;
    }

    private async Task<Lesson?> GetWithTopicsAsync(int lessonId)
        => await _dbContext.Set<Lesson>()
        .Include(l => l.Topics)
        .FirstOrDefaultAsync(e => e.Id == lessonId);

    public async Task AddTopicAsync(int lessonId, Topic topic)
    {
        var lesson = await GetWithTopicsAsync(lessonId) ?? throw new InvalidIdException("Lesson does not exist.");


        if (lesson.IsCustom)
            throw new InvalidIdException("This is a custom lesson.");

        if (lesson.CourseId != topic.CourseId)
            throw new CourseMismatchException("The topic and lesson belong to different course.");

        if (!lesson.Topics.Contains(topic))
        {
            lesson.Topics.Add(topic);
        }
    }

    public async Task RemoveTopicAsync(int lessonId, Topic topic)
    {
        var lesson = await GetWithTopicsAsync(lessonId)
            ?? throw new InvalidIdException("Lesson does not exist.");
        lesson.Topics.Remove(topic);
    }

    public async Task<IEnumerable<Lesson>> GetLessonsFromCourseAsync(int courseId, LessonFilter filter)
    {
        var lessons = await _dbContext.Set<Lesson>()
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
                var isFavorite = await IsFavoriteAsync(lesson.Id);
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
                var isVisible = await IsVisibleToSelfAsync(lesson.Id);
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

            return lessons.Where(l => l.IsCustom && l.AuthorId == roleGuard.User.Id).ToList();
        }

        return lessons.Where(l => !l.IsCustom || l.IsCustom && l.AuthorId == roleGuard.User.Id).ToList();
    }

    public async Task<IEnumerable<Lesson>> GetBuiltInLessonsFromCourseOrderedAsync(int courseId, StudyMapFilter filter)
    {
        var lessons = _dbContext.Set<UserLesson>()
            .Where(ul => ul.UserId == roleGuard.User.Id && ul.IsVisible)
            .Select(ul => ul.Lesson)
            .Where(l => l.CourseId == courseId && !l.IsCustom
                && (filter.Level == null || filter.Level == l.Level));

        if (filter.Page != null && filter.Page > 0 && filter.Limit != null && filter.Limit > 0)
        {
            var skip = (filter.Page.Value - 1) * filter.Limit.Value;
            lessons = lessons.OrderBy(l => l.OrderOnMap)
                .Skip(skip)
                .Take(filter.Limit.Value);
        }

        return await lessons.OrderBy(l => l.OrderOnMap).ToListAsync();

    }

    public async Task<Lesson> GetForUserAsync(int lessonId)
    {
        var lesson = await _dbContext.Set<Lesson>()
            .Include(l => l.LessonItems)
            .Include(l => l.Author)
            .FirstOrDefaultAsync(l => l.Id == lessonId)
                ?? throw new InvalidIdException("Lesson does not exist.");

        if (lesson.IsCustom && lesson.AuthorId!= roleGuard.User.Id)
            throw new AccessDeniedException("You are not allowed to access this lesson.");

        return lesson;
    }

    public async Task<bool> IsFavoriteAsync(int lessonId)
    {
        var userLesson = await _dbContext.Set<UserLesson>()
            .FirstOrDefaultAsync(e => e.LessonId == lessonId && e.UserId == roleGuard.User.Id)
                ?? throw new InvalidIdException("Lesson does not exist or is not available for this user.");

        return userLesson.IsFavorite;
    }

    public async Task<bool> IsVisibleToSelfAsync(int lessonId)
    {
        var userLesson = await _dbContext.Set<UserLesson>()
            .FirstOrDefaultAsync(e => e.LessonId == lessonId && e.UserId == roleGuard.User.Id)
                ?? throw new InvalidIdException("Lesson does not exist or is not available for this user.");

        return userLesson.IsVisible;
    }

    public async Task<bool> IsVisibleAsync(int userId, int lessonId)
    {
        var userLesson = await _dbContext.Set<UserLesson>()
            .FirstOrDefaultAsync(e => e.LessonId == lessonId && e.UserId == userId)
            ?? throw new InvalidIdException("Lesson does not exist or is not available for this user.");
        
        return userLesson.IsVisible;
    }

    public async Task<IEnumerable<UserTopic>> GetUserTopicsAsync(int lessonId)
    {
        var lesson = await _dbContext.Set<Lesson>()
            .Include(l => l.Topics)
            .ThenInclude(t => t.UserTopics)
            .FirstOrDefaultAsync(e => e.Id == lessonId)
                ?? throw new InvalidIdException("Lesson does not exist.");
        
        return await lesson.Topics.AsQueryable()
            .SelectMany(t => t.UserTopics)
            .Include(ut => ut.Topic)
            .Where(ut => ut.UserId == roleGuard.User.Id)
            .ToListAsync();
    }

    public async Task<bool> EnableOwnAsync(int lessonId)
    {
        var userLesson = await _dbContext.Set<UserLesson>()
            .FirstOrDefaultAsync(e => e.LessonId == lessonId && e.UserId == roleGuard.User.Id)
            ?? throw new InvalidIdException("Lesson could not be found.");
        
        if (userLesson.IsVisible)
        {
            return false;
        }

        userLesson.IsVisible = true;
        return true;
    }

    public async Task<bool> EnableLessonAsync(int userId, int lessonId)
    {
        var userLesson = await _dbContext.Set<UserLesson>()
            .FirstOrDefaultAsync(e => e.LessonId == lessonId && e.UserId == userId)
                ?? throw new InvalidIdException("Lesson could not be found.");

        if (userLesson.IsVisible)
        {
            return false;
        }

        userLesson.IsVisible = true;
        return true;
    }

    public async Task<bool> DisableOwnAsync(int lessonId)
    {
        var userLesson = await _dbContext.Set<UserLesson>().FirstOrDefaultAsync(e => e.LessonId == lessonId && e.UserId == roleGuard.User.Id)
            ?? throw new InvalidIdException("Lesson could not be found.");
        
        if (!userLesson.IsVisible)
        {
            return false;
        }
        userLesson.IsVisible = false;
        
        return true;
    }

    public async Task<LessonFeedback?> GetFeedbackAsync(int lessonId)
    {
        var userLesson = await _dbContext.Set<UserLesson>()
            .Include(ul => ul.Feedback)
            .FirstOrDefaultAsync(e => e.LessonId == lessonId && e.UserId == roleGuard.User.Id)
                ?? throw new InvalidIdException("Lesson does not exist or is not available for this user.");
        
        return userLesson.Feedback;
    }

    public async Task AddFeedbackAsync(int lessonId, LessonFeedback feedback)
    {
        var userLesson = await _dbContext.Set<UserLesson>()
            .Include(ul => ul.Feedback)
            .FirstOrDefaultAsync(e => e.LessonId == lessonId && e.UserId == roleGuard.User.Id)
                ?? throw new InvalidIdException("Lesson does not exist or is not available for this user.");
        
        userLesson.Feedback = feedback;
    }

    public async Task SetFavoriteAsync(int lessonId, bool favorite)
    {
        var userLesson = await _dbContext.Set<UserLesson>()
            .FirstOrDefaultAsync(e => e.LessonId == lessonId && e.UserId == roleGuard.User.Id)
            ?? throw new InvalidIdException("Lesson could not be found.");
        
        userLesson.IsFavorite = favorite;
    }

    public async Task DeleteCustomAsync(int lessonId)
    {
        var lesson = await GetByIdAsync(lessonId) ?? throw new InvalidIdException("Lesson does not exist.");

        if (!lesson.IsCustom || lesson.AuthorId != roleGuard.User.Id)
            throw new AccessDeniedException("You are not allowed to delete this lesson.");

        Remove(lesson);
    }

    public async Task AddToSelfAsync(int lessonId)
    {
        var lesson = await _dbContext.Set<Lesson>()
            .Include(l => l.Users)
            .Include(l => l.LessonItems)
            .ThenInclude(l => l.Users)
            .FirstOrDefaultAsync(l => l.Id == lessonId)
                ?? throw new InvalidIdException("Lesson does not exist.");

        if (!lesson.Users.Contains(roleGuard.User))
            lesson.Users.Add(roleGuard.User);

        foreach (var item in lesson.LessonItems)
        {
            if (!item.Users.Contains(roleGuard.User))
                item.Users.Add(roleGuard.User);
        }
    }

    public async Task AddToUserAsync(int lessonId, User user)
    {
        var lesson = await _dbContext.Set<Lesson>()
            .Include(l => l.Users)
            .Include(l => l.LessonItems)
            .ThenInclude(l => l.Users)
            .FirstOrDefaultAsync(l => l.Id == lessonId)
                ?? throw new InvalidIdException("Lesson does not exist.");
        
        if (!lesson.Users.Contains(user))
            lesson.Users.Add(user);
        
        foreach (var item in lesson.LessonItems)
        {
            if (!item.Users.Contains(user))
                item.Users.Add(user);
        }
    }

    public async Task<bool> UserHasAccessAsync(int lessonId)
    {
        var lesson = await _dbContext.Set<Lesson>().FirstOrDefaultAsync(l => l.Id == lessonId)
            ?? throw new InvalidIdException("Lesson does not exist.");
        
        if (!roleGuard.Roles.Contains(RoleNames.PremiumUser) && lesson.Level >= LessonLevel.C1)
        {
            return false;
        }

        return !lesson.IsCustom || lesson.AuthorId == roleGuard.User.Id;
    }

    public async Task<IEnumerable<User>> GetUsersAsync(int lessonId)
        => await _dbContext.Set<Lesson>()
            .Where(e => e.Id == lessonId)
            .Include(c => c.Users)
            .SelectMany(c => c.Users)
            .ToListAsync();

    public async Task<UserLesson> GetUserLessonAsync(int lessonId)
        => await _dbContext.Set<UserLesson>()
            .Where(e => e.LessonId == lessonId && e.UserId == roleGuard.User.Id)
            .FirstOrDefaultAsync()
                ?? throw new InvalidIdException("Lesson does not exist.");

    public async Task<Lesson> GetWithItemsAsync(int lessonId)
        => await _dbContext.Set<Lesson>()
            .Include(l => l.LessonItems)
            .FirstOrDefaultAsync(e => e.Id == lessonId)
                ?? throw new InvalidIdException("Lesson does not exist.");

    public async Task<bool> RemoveWordAsync(int lessonId, Word item)
    {
        var lesson = await GetWithItemsAsync(lessonId) ?? throw new InvalidIdException("Lesson does not exist.");

        if (lesson.LessonItems.Remove(item))
        {
            lesson.ItemsTotal--;
            return true;
        }

        return false;
    }

    public async Task<Lesson?> GetFirstInCourseByLevelAsync(int courseId, LessonLevel level)
        => await _dbContext.Set<Lesson>()
            .Where(l => l.CourseId == courseId && l.Level == level)
            .OrderBy(l => l.OrderOnMap)
            .FirstOrDefaultAsync();
}
