using Eduriam.Data.Constants;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Filters;
using Eduriam.Data.Identity;
using Eduriam.Data.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Repositories;


public class LessonRepository(AppDbContenxt dataContext, IRoleGuard roleGuard) : RepositoryBase<Lesson>(dataContext), ILessonRepository
{
    public async Task<bool> AddLessonItemAsync(int lessonId, Atom item)
    {
        var lesson = await GetWithItemsAsync(lessonId) ?? throw new InvalidIdException("Lesson does not exist.");
        return true;

    }

    public async Task<IEnumerable<Lesson>> GetLessonsFromCourseAsync(int courseId, LessonFilter filter)
    {
        var lessons = await _dbContext.Set<Lesson>()
            .Where(l => l.CourseId == courseId
                && (filter.SearchName == null || l.Name != null && l.Name.Contains(filter.SearchName)))
            .ToListAsync();

        return lessons.ToList();
    }

    public async Task<IEnumerable<Lesson>> GetBuiltInLessonsFromCourseOrderedAsync(int courseId, StudyMapFilter filter)
    {
        var lessons = _dbContext.Set<UserLesson>()
            .Where(ul => ul.UserId == roleGuard.User.Id)
            .Select(ul => ul.Lesson)
            .Where(l => l.CourseId == courseId);

        if (filter.Page != null && filter.Page > 0 && filter.Limit != null && filter.Limit > 0)
        {
            var skip = (filter.Page.Value - 1) * filter.Limit.Value;
            lessons = lessons
                .Skip(skip)
                .Take(filter.Limit.Value);
        }

        return await lessons.ToListAsync();

    }

    public async Task<Lesson> GetForUserAsync(int lessonId)
    {
        var lesson = await _dbContext.Set<Lesson>()
            .FirstOrDefaultAsync(l => l.Id == lessonId)
                ?? throw new InvalidIdException("Lesson does not exist.");


        return lesson;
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

    public async Task<IEnumerable<User>> GetUsersAsync(int lessonId)
        => await _dbContext.Set<Lesson>()
            .Where(e => e.Id == lessonId)
            .Include(c => c.UserLessons)
            .SelectMany(c => c.UserLessons.Select(x =>x.User))
            .ToListAsync();

    public async Task<UserLesson> GetUserLessonAsync(int lessonId)
        => await _dbContext.Set<UserLesson>()
            .Where(e => e.LessonId == lessonId && e.UserId == roleGuard.User.Id)
            .FirstOrDefaultAsync()
                ?? throw new InvalidIdException("Lesson does not exist.");

    public async Task<Lesson> GetWithItemsAsync(int lessonId)
        => await _dbContext.Set<Lesson>()
            .FirstOrDefaultAsync(e => e.Id == lessonId)
                ?? throw new InvalidIdException("Lesson does not exist.");
}
