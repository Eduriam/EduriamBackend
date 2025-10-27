using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Enums;
using Eduriam.Data.Entities.Relations;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Identity;
using Eduriam.Data.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Repositories;

public class LessonItemRepository(AppDbContenxt dataContext, IRoleGuard roleGuard) : RepositoryBase<LessonItem>(dataContext), ILessonItemRepository
{

    public void AddItem(LessonItem item)
        => _dbContext.Set<LessonItem>()
            .Add(item);

    public async Task<IEnumerable<LessonItem>> GetNewInLessonOrderedAsync(int lessonId)
    {
        var lesson = await _dbContext.Set<Lesson>()
            .FirstOrDefaultAsync(l => l.Id == lessonId) ?? throw new InvalidIdException("Lesson does not exist.");

        var items = await _dbContext.Set<LessonItem>()
            .Include(li => li.Lessons)
            .Where(li => li.Lessons.Contains(lesson))
            .SelectMany(li => li.UserLessonItems)
            .Where(ul => ul.UserId == roleGuard.User.Id && ul.ItemState == LessonItemState.New)
            .Select(ul => ul.LessonItem)
            .Distinct()
            .ToListAsync();

        List<LessonItem> res = new();

        foreach (var item in items)
        {
            res.Add(await _dbContext.Set<LessonItem>()
                .Include(li => li.Lessons)
                .FirstAsync(li => li.Id == item.Id));
        }

        return res.OrderBy(li => GetOrderInLessonNotNullAsync(lessonId, li.Id)).ToList();

    }

    public async Task<IEnumerable<LessonItem>> GetOverdueToReviewInCourseOrderedAsync(int courseId)
    {
        var course = _dbContext.Set<Course>()
            .Include(c => c.Lessons)
            .ThenInclude(l => l.LessonItems)
            .ThenInclude(li => li.UserLessonItems)
            .Where(c => c.Id == courseId);

        if (course == null)
            throw new InvalidIdException("Course does not exist.");

        var items = await course.SelectMany(c => c.Lessons)
            .SelectMany(l => l.LessonItems)
            .SelectMany(li => li.UserLessonItems)
            .Where(ul => ul.UserId == roleGuard.User.Id && ul.ItemState == LessonItemState.Review && ul.DateToReview <= DateTime.Now)
            .Select(ul => ul.LessonItem)
            .Distinct()
            .ToListAsync();

        List<LessonItem> res = new();
        foreach (var item in items)
        {
            res.Add(await _dbContext.Set<LessonItem>()
                .Include(li => li.Lessons)
                .FirstAsync(li => li.Id == item.Id));
        }
        return res.OrderBy(li => GetDateToReviewAsync(li.Id))
            .ToList();
    }

    public async Task<IEnumerable<LessonItem>> GetToReviewInLessonOrderedAsync(int lessonId)
    {
        var lesson = await _dbContext.Set<Lesson>()
            .FirstOrDefaultAsync(l => l.Id == lessonId)
                ?? throw new InvalidIdException("Lesson does not exist.");

        var items = await _dbContext.Set<UserLessonItem>()
            .Include(ul => ul.LessonItem)
            .ThenInclude(li => li.Lessons)
            .Where(ul => ul.UserId == roleGuard.User.Id && ul.ItemState == LessonItemState.Review)
            .Select(ul => ul.LessonItem)
            .Where(li => li.Lessons.Contains(lesson))
            .Distinct()
            .ToListAsync();

        List<LessonItem> res = new();
        foreach (var item in items)
        {
            res.Add(await _dbContext.Set<LessonItem>()
                .Include(li => li.Lessons)
                .FirstAsync(li => li.Id == item.Id));
        }

        return res.OrderBy(li => GetDateToReviewAsync(li.Id))
            .ToList();
    }

    public async Task<UserLessonItem> GetUserLessonItemAsync(int itemId)
        => await _dbContext.Set<UserLessonItem>()
            .FirstOrDefaultAsync(ul => ul.UserId == roleGuard.User.Id && ul.LessonItemId == itemId)
                ?? throw new InvalidIdException("Lesson item does not exist.");

    public async Task RemoveExerciseAsync(int lessonItemId, Exercise exercise)
    {
        var item = await _dbContext.Set<LessonItem>()
            .Include(l => l.Exercises)
            .FirstOrDefaultAsync(e => e.Id == lessonItemId);
        
        if (item == null || !item.Exercises.Contains(exercise))
            throw new InvalidIdException("Lesson item does not exist.");
        
        item.Exercises.Remove(exercise);
    }

    private async Task<int> GetOrderInLessonNotNullAsync(int lessonId, int lessonItemId)
    {
        var order = (await _dbContext.Set<LessonItemLesson>()
            .FirstOrDefaultAsync(lil => lil.LessonId == lessonId && lil.LessonItemId == lessonItemId))?
            .OrderInLesson;

        return order ?? int.MaxValue;
    }

    private async Task<DateTime?> GetDateToReviewAsync(int lessonItemId)
        => (await _dbContext.Set<UserLessonItem>()
            .FirstOrDefaultAsync(ul => ul.UserId == roleGuard.User.Id && ul.LessonItemId == lessonItemId))?
            .DateToReview;

    public async Task AddToUserAsync(int lessonItemId, User user)
    {
        var lessonItem = await _dbContext.Set<LessonItem>()
            .Include(l => l.Users)
            .FirstOrDefaultAsync(l => l.Id == lessonItemId);

        if (lessonItem == null || lessonItem.Users.Contains(user))
            throw new InvalidIdException("Lesson item does not exist.");
        
        lessonItem.Users.Add(user);
    }

    public async Task<IEnumerable<UserLesson>> GetUserLessonsAsync(int lessonItemId)
        => await _dbContext.Set<LessonItem>()
            .Where(li => li.Id == lessonItemId)
            .SelectMany(li => li.Lessons)
            .SelectMany(l => l.UserLessons)
            .Include(l => l.Lesson)
            .Where(ul => ul.UserId == roleGuard.User.Id)
            .ToListAsync();
}
