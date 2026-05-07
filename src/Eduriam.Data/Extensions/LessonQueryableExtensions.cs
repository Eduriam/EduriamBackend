using Eduriam.Data.Entities;

namespace Eduriam.Data.Extensions;

public static class LessonQueryableExtensions
{
    public static IOrderedQueryable<Lesson> OrderByCourseStructure(this IQueryable<Lesson> lessons) =>
        lessons
            .OrderBy(l => l.Section.Chapter.Order)
            .ThenBy(l => l.Section.Order)
            .ThenBy(l => l.Order);
}
