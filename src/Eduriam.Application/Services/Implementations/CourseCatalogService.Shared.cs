using Eduriam.Data.Entities;

namespace Eduriam.Application.Services.Implementations;

public partial class CourseCatalogService
{
    private static IOrderedQueryable<Lesson> OrderLessonsForCatalog(IQueryable<Lesson> lessons) =>
        lessons
            .OrderBy(l => l.Section.Chapter.CourseId)
            .ThenBy(l => l.Section.Chapter.Order)
            .ThenBy(l => l.Section.Order)
            .ThenBy(l => l.Order);

    private static int? FindFirstIncompleteLessonId(IReadOnlyList<int> orderedLessonIds, HashSet<int> completedLessonIds)
    {
        foreach (var lessonId in orderedLessonIds)
        {
            if (!completedLessonIds.Contains(lessonId))
                return lessonId;
        }

        return null;
    }
}
