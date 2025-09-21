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

public class LessonItemRepository(AppDbContenxt dataContext, IRoleGuard roleGuard) : RepositoryBase<LessonItem>(dataContext), ILessonItemRepository
{
    public void AddWord(Word word)
    {
        dataContext.Set<Word>().Add(word);
        word.Type = LessonType.Vocabulary;
    }

    public void AddItem(LessonItem item)
        => dataContext.Set<LessonItem>()
            .Add(item);

    public async Task<IEnumerable<LessonItem>> GetNewInLessonOrdered(int lessonId)
    {
        var lesson = await dataContext.Set<Lesson>()
            .FirstOrDefaultAsync(l => l.Id == lessonId) ?? throw new InvalidIDException("Lesson does not exist.");

        var items = await dataContext.Set<LessonItem>()
            .Include(li => li.Lessons)
            .Where(li => li.Lessons.Contains(lesson))
            .SelectMany(li => li.UserLessonItems)
            .Where(ul => ul.UserId == roleGuard.user.Id && ul.ItemState == LessonItemState.New)
            .Select(ul => ul.LessonItem)
            .Distinct()
            .ToListAsync();

        List<LessonItem> res = new();

        foreach (var item in items)
        {
            res.Add(await dataContext.Set<LessonItem>()
                .Include(li => li.LearningSteps)
                .Include(li => li.Lessons)
                .FirstAsync(li => li.Id == item.Id));
        }

        return res.OrderBy(li => GetOrderInLessonNotNull(lessonId, li.Id)).ToList();

    }

    public async Task<IEnumerable<LessonItem>> GetOverdueToReviewInCourseOrdered(int courseId)
    {
        var course = dataContext.Set<Course>()
            .Include(c => c.Lessons)
            .ThenInclude(l => l.LessonItems)
            .ThenInclude(li => li.UserLessonItems)
            .Where(c => c.Id == courseId);

        if (course == null)
            throw new InvalidIDException("Course does not exist.");

        var items = await course.SelectMany(c => c.Lessons)
            .SelectMany(l => l.LessonItems)
            .SelectMany(li => li.UserLessonItems)
            .Where(ul => ul.UserId == roleGuard.user.Id && ul.ItemState == LessonItemState.Review && ul.DateToReview <= DateTime.Now)
            .Select(ul => ul.LessonItem)
            .Distinct()
            .ToListAsync();

        List<LessonItem> res = new();
        foreach (var item in items)
        {
            res.Add(await dataContext.Set<LessonItem>()
                .Include(li => li.LearningSteps)
                .Include(li => li.Lessons)
                .FirstAsync(li => li.Id == item.Id));
        }
        return res.OrderBy(li => GetDateToReview(li.Id))
            .ToList();
    }

    public async Task<IEnumerable<LessonItem>> GetToReviewInLessonOrdered(int lessonId)
    {
        var lesson = await dataContext.Set<Lesson>()
            .FirstOrDefaultAsync(l => l.Id == lessonId);

        if (lesson == null)
            throw new InvalidIDException("Lesson does not exist.");

        var items = await dataContext.Set<UserLessonItem>()
            .Include(ul => ul.LessonItem)
            .ThenInclude(li => li.Lessons)
            .Where(ul => ul.UserId == roleGuard.user.Id && ul.ItemState == LessonItemState.Review)
            .Select(ul => ul.LessonItem)
            .Where(li => li.Lessons.Contains(lesson))
            .Distinct()
            .ToListAsync();

        List<LessonItem> res = new();
        foreach (var item in items)
        {
            res.Add(await dataContext.Set<LessonItem>()
                .Include(li => li.LearningSteps)
                .Include(li => li.Lessons)
                .FirstAsync(li => li.Id == item.Id));
        }

        return res.OrderBy(li => GetDateToReview(li.Id))
            .ToList();
    }

    public async Task<Word?> GetWordById(int wordId)
        => await dataContext.Set<Word>()
            .FirstOrDefaultAsync(e => e.Id == wordId);

    public async Task<Word?> GetWordWithExamples(int wordId)
        => await dataContext.Set<Word>()
            .Include(w => w.Examples)
            .FirstOrDefaultAsync(e => e.Id == wordId);

    public async Task<UserLessonItem> GetUserLessonItem(int itemId)
        => await dataContext.Set<UserLessonItem>()
            .FirstOrDefaultAsync(ul => ul.UserId == roleGuard.user.Id && ul.LessonItemId == itemId)
                ?? throw new InvalidIDException("Lesson item does not exist.");

    public async Task RemoveExercise(int lessonItemId, Exercise exercise)
    {
        var item = await dataContext.Set<LessonItem>()
            .Include(l => l.Exercises)
            .FirstOrDefaultAsync(e => e.Id == lessonItemId);
        
        if (item == null || !item.Exercises.Contains(exercise))
            throw new InvalidIDException("Lesson item does not exist.");
        
        item.Exercises.Remove(exercise);
    }

    private async Task<int> GetOrderInLessonNotNull(int lessonId, int lessonItemId)
    {
        var order = (await dataContext.Set<LessonItemLesson>()
            .FirstOrDefaultAsync(lil => lil.LessonId == lessonId && lil.LessonItemId == lessonItemId))?
            .OrderInLesson;
        return order ?? int.MaxValue;
    }

    private async Task<DateTime?> GetDateToReview(int lessonItemId)
        => (await dataContext.Set<UserLessonItem>()
            .FirstOrDefaultAsync(ul => ul.UserId == roleGuard.user.Id && ul.LessonItemId == lessonItemId))?
            .DateToReview;

    public async Task AddToUser(int lessonItemId, User user)
    {
        var lessonItem = await dataContext.Set<LessonItem>()
            .Include(l => l.Users)
            .FirstOrDefaultAsync(l => l.Id == lessonItemId);

        if (lessonItem == null || lessonItem.Users.Contains(user))
            throw new InvalidIDException("Lesson item does not exist.");
        
        lessonItem.Users.Add(user);
    }

    public async Task<IEnumerable<UserLesson>> GetUserLessons(int lessonItemId)
        => await dataContext.Set<LessonItem>()
            .Where(li => li.Id == lessonItemId)
            .SelectMany(li => li.Lessons)
            .SelectMany(l => l.UserLessons)
            .Include(l => l.Lesson)
            .Where(ul => ul.UserId == roleGuard.user.Id)
            .ToListAsync();

    public async Task<IEnumerable<Word>> GetVocabularyInCourse(int courseId, VocabularyFilter filter)
    {
        var course = await GetById(courseId);

        if (course is null)
            throw new InvalidIDException("Course does not exist.");

        var vocab = await dataContext.Set<Course>()
            .Where(c => c.Id == courseId)
            .SelectMany(c => c.Lessons)
            .SelectMany(l => l.LessonItems)
            .OfType<Word>()
            .Distinct()
            .Where(w => filter.SearchName == null
                || w.NameL1 != null && w.NameL1.StartsWith(filter.SearchName)
                || w.NameL2 != null && w.NameL2.StartsWith(filter.SearchName))
            .ToListAsync();

        if (filter.Favorite != null)
        {
            vocab = vocab.Where(w => filter.Favorite == w.UserLessonItems.Any(e => e.LessonItemId == w.Id && e.UserId == roleGuard.user.Id))
                .ToList();
        }

        return vocab;
    }

    public async Task<bool> WordInCourse(int wordId, int courseId)
    {
        var lessons = await dataContext.Set<Word>().Where(li => li.Id == wordId).SelectMany(li => li.Lessons).ToListAsync();
        foreach (var lesson in lessons)
        {
            if (lesson.CourseId == courseId)
                return true;
        }
        return false;
    }

    public async Task<bool> IsFavorite(int lessonItemId)
    {
        var userLessonItem = await dataContext.Set<UserLessonItem>()
            .FirstOrDefaultAsync(e => e.LessonItemId == lessonItemId && e.UserId == roleGuard.user.Id);

        if (userLessonItem == null)
            throw new InvalidIDException("Lesson item does not exist.");
        
        return userLessonItem.IsFavorite;
    }
}
