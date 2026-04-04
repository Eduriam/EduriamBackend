using Eduriam.Data.Data;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class CourseProgressComputation(AppDbContext dbContext) : ICourseProgressComputation
{
    public async Task<Dictionary<int, int>> GetLessonCountsByCourseAsync(List<int> courseIds)
    {
        if (courseIds.Count == 0)
            return new Dictionary<int, int>();

        var rows = await dbContext.Lessons
            .AsNoTracking()
            .Where(l => courseIds.Contains(l.Section.Chapter.CourseId))
            .GroupBy(l => l.Section.Chapter.CourseId)
            .Select(g => new { CourseId = g.Key, Count = g.Count() })
            .ToListAsync();

        return rows.ToDictionary(e => e.CourseId, e => e.Count);
    }

    public async Task<Dictionary<int, int>> GetCompletedLessonCountsByUserAndCoursesAsync(int userId, List<int> courseIds)
    {
        if (courseIds.Count == 0)
            return new Dictionary<int, int>();

        var rows = await dbContext.UserLessons
            .AsNoTracking()
            .Where(ul => ul.UserId == userId && ul.IsCompleted && courseIds.Contains(ul.Lesson.Section.Chapter.CourseId))
            .GroupBy(ul => ul.Lesson.Section.Chapter.CourseId)
            .Select(g => new { CourseId = g.Key, Count = g.Count() })
            .ToListAsync();

        return rows.ToDictionary(e => e.CourseId, e => e.Count);
    }

    public async Task<Dictionary<int, int>> GetLessonCountsByChapterAsync(List<int> chapterIds)
    {
        if (chapterIds.Count == 0)
            return new Dictionary<int, int>();

        var rows = await dbContext.Lessons
            .AsNoTracking()
            .Where(l => chapterIds.Contains(l.Section.ChapterId))
            .GroupBy(l => l.Section.ChapterId)
            .Select(g => new { ChapterId = g.Key, Count = g.Count() })
            .ToListAsync();

        return rows.ToDictionary(e => e.ChapterId, e => e.Count);
    }

    public async Task<Dictionary<int, int>> GetCompletedLessonCountsByUserAndChaptersAsync(int userId, List<int> chapterIds)
    {
        if (chapterIds.Count == 0)
            return new Dictionary<int, int>();

        var rows = await dbContext.UserLessons
            .AsNoTracking()
            .Where(ul => ul.UserId == userId && ul.IsCompleted && chapterIds.Contains(ul.Lesson.Section.ChapterId))
            .GroupBy(ul => ul.Lesson.Section.ChapterId)
            .Select(g => new { ChapterId = g.Key, Count = g.Count() })
            .ToListAsync();

        return rows.ToDictionary(e => e.ChapterId, e => e.Count);
    }
}
