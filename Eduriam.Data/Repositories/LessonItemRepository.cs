using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Identity;
using Eduriam.Data.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Repositories;

public class LessonItemRepository(AppDbContenxt dataContext, IRoleGuard roleGuard) : RepositoryBase<Atom>(dataContext), ILessonItemRepository
{
    public void AddItem(Atom item)
        => _dbContext.Set<Atom>()
            .Add(item);

    public async Task<IEnumerable<Atom>> GetNewInLessonOrderedAsync(int lessonId)
    {
        var lesson = await _dbContext.Set<Lesson>()
            .FirstOrDefaultAsync(l => l.Id == lessonId) ?? throw new InvalidIdException("Lesson does not exist.");

        var items = await _dbContext.Set<Atom>()
            .Distinct()
            .ToListAsync();

        List<Atom> res = new();

        foreach (var item in items)
        {
            res.Add(await _dbContext.Set<Atom>()
                .FirstAsync(li => li.Id == item.Id));
        }

        return res.ToList();

    }

    public async Task<IEnumerable<Atom>> GetOverdueToReviewInCourseOrderedAsync(int courseId)
    {
        //var course = _dbContext.Set<Course>()
        //    .Include(c => c.Lessons)
        //    .ThenInclude(li => li.UserLessonItems)
        //    .Where(c => c.Id == courseId);

        //if (course == null)
        //    throw new InvalidIdException("Course does not exist.");

        //var items = await course.SelectMany(c => c.Lessons)
        //    .SelectMany(li => li.UserLessonItems)
        //    .Where(ul => ul.UserId == roleGuard.User.Id && ul.ItemState == LessonItemState.Review && ul.DateToReview <= DateTime.Now)
        //    .Select(ul => ul.LessonItem)
        //    .Distinct()
        //    .ToListAsync();

        //List<Atom> res = new();
        //foreach (var item in items)
        //{
        //    res.Add(await _dbContext.Set<Atom>()
        //        .Include(li => li.Lessons)
        //        .FirstAsync(li => li.Id == item.Id));
        //}
        //return res.OrderBy(li => GetDateToReviewAsync(li.Id))
        //    .ToList();

        return [];
    }

    public async Task<IEnumerable<Atom>> GetToReviewInLessonOrderedAsync(int lessonId)
    {
        //var lesson = await _dbContext.Set<Lesson>()
        //    .FirstOrDefaultAsync(l => l.Id == lessonId)
        //        ?? throw new InvalidIdException("Lesson does not exist.");

        //var items = await _dbContext.Set<UserAtomProgress>()
        //    .Include(ul => ul.Atom)
        //    .Where(ul => ul.UserId == roleGuard.User.Id && ul.ItemState == LessonItemState.Review)
        //    .Select(ul => ul.Ato)
        //    .Where(li => li.Lessons.Contains(lesson))
        //    .Distinct()
        //    .ToListAsync();

        //List<Atom> res = new();
        //foreach (var item in items)
        //{
        //    res.Add(await _dbContext.Set<Atom>()
        //        .FirstAsync(li => li.Id == item.Id));
        //}

        //return res.OrderBy(li => GetDateToReviewAsync(li.Id))
        //    .ToList();

        return [];
    }

    public async Task<UserAtomProgress> GetUserLessonItemAsync(int itemId)
        => await _dbContext.Set<UserAtomProgress>()
            .FirstOrDefaultAsync(ul => ul.UserId == roleGuard.User.Id && ul.AtomId == itemId)
                ?? throw new InvalidIdException("Lesson item does not exist.");

    private async Task<DateTime?> GetDateToReviewAsync(int lessonItemId)
        => (await _dbContext.Set<UserAtomProgress>()
            .FirstOrDefaultAsync(ul => ul.UserId == roleGuard.User.Id && ul.AtomId == lessonItemId))?
            .DateToReview;
}
