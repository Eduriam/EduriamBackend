using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Models.Courses.Catalog;
using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public partial class ProductService
{
    private sealed record LearningPathCatalogUserData(
        Dictionary<int, int> LessonTotalsByCourse,
        Dictionary<int, int> CompletedByCourse,
        HashSet<int> CompletedLessonIds,
        Dictionary<int, List<int>> LessonsOrderedByCourse);

    private async Task<Dictionary<int, CourseCatalogLearningPathModel>> BuildLearningPathModelsByProductIdsAsync(List<int> productIds)
    {
        if (productIds.Count == 0)
            return [];

        var paths = await dbContext.StudyPaths
            .AsNoTracking()
            .Where(p => productIds.Contains(p.ProductId))
            .Include(p => p.Product)
            .Include(p => p.StudyPathCourses)
            .ThenInclude(spc => spc.Course)
            .ThenInclude(c => c.Product)
            .ToListAsync();

        var byProductId = paths.ToDictionary(p => p.ProductId);

        if (productIds.Any(id => !byProductId.ContainsKey(id)))
            throw new NotFoundException(ErrorCodes.StudyPathNotFound);

        var hasUser = currentUserContext.TryGetUserId(out var userId);
        var allMemberCourseIds = paths
            .SelectMany(p => p.StudyPathCourses.OrderBy(spc => spc.Order).Select(spc => spc.CourseId))
            .Distinct()
            .ToList();

        LearningPathCatalogUserData? userData = null;
        if (hasUser && allMemberCourseIds.Count > 0)
            userData = await LoadLearningPathCatalogUserDataAsync(userId, allMemberCourseIds);

        var result = new Dictionary<int, CourseCatalogLearningPathModel>(productIds.Count);
        foreach (var productId in productIds)
        {
            var path = byProductId[productId];
            result[productId] = MapStudyPathToCatalogModel(path, productId, hasUser, userData);
        }

        return result;
    }

    private async Task<LearningPathCatalogUserData> LoadLearningPathCatalogUserDataAsync(int userId, List<int> memberCourseIds)
    {
        var lessonTotalsByCourse = await courseProgressComputation.GetLessonCountsByCourseAsync(memberCourseIds);
        var completedByCourse = await courseProgressComputation.GetCompletedLessonCountsByUserAndCoursesAsync(userId, memberCourseIds);

        var completedPathLessons = await dbContext.UserLessons
            .AsNoTracking()
            .Where(ul => ul.UserId == userId && ul.IsCompleted && memberCourseIds.Contains(ul.Lesson.Section.Chapter.CourseId))
            .Select(ul => ul.LessonId)
            .ToListAsync();

        var lessonOrderRows = await OrderLessonsForCatalog(
                dbContext.Lessons
                    .AsNoTracking()
                    .Where(l => memberCourseIds.Contains(l.Section.Chapter.CourseId)))
                    .Select(l => new
                    {
                        l.Id,
                        CourseId = l.Section.Chapter.CourseId
                    })
                    .ToListAsync();

        var lessonsOrderedByCourse = lessonOrderRows
            .GroupBy(r => r.CourseId)
            .ToDictionary(g => g.Key, g => g.Select(r => r.Id).ToList());

        return new LearningPathCatalogUserData(lessonTotalsByCourse, completedByCourse, completedPathLessons.ToHashSet(), lessonsOrderedByCourse);
    }

    private static CourseCatalogLearningPathModel MapStudyPathToCatalogModel(
        StudyPath path,
        int productId,
        bool hasUser,
        LearningPathCatalogUserData? userData)
    {
        var orderedLinks = path.StudyPathCourses.OrderBy(spc => spc.Order).ToList();
        var model = new CourseCatalogLearningPathModel
        {
            Id = productId,
            Name = path.Product!.Name,
            ThumbnailUrl = path.Product!.ThumbnailUrl,
            Description = path.Product!.Description,
            Category = path.Product!.Category,
            LogoId = path.Product!.LogoId,
            ShortDescription = path.Product!.ShortDescription,
            Premium = path.Product!.Premium,
            Enrolled = hasUser
                ? false
                : null,
            UserCertificate = null,
        };

        var summaries = new List<LearningPathCourseSummaryModel>(orderedLinks.Count);
        var sumTotal = 0;
        var sumDone = 0;
        foreach (var link in orderedLinks)
        {
            var c = link.Course;
            int? memberProgress = null;
            if (userData is not null)
            {
                var t = userData.LessonTotalsByCourse.GetValueOrDefault(c.Id);
                var d = userData.CompletedByCourse.GetValueOrDefault(c.Id);
                memberProgress = CourseProgressMath.ToProgressPercent(d, t);
                sumTotal += t;
                sumDone += d;
            }

            summaries.Add(new LearningPathCourseSummaryModel
            {
                Id = c.ProductId,
                Name = c.Product!.Name,
                UserProgress = memberProgress,
            });
        }

        model.Courses = summaries;

        if (hasUser)
            model.UserProgress = CourseProgressMath.ToProgressPercent(sumDone, sumTotal);

        if (userData is not null)
            model.UpcomingLessonId = FindUpcomingLessonForPath(orderedLinks, userData);

        return model;
    }

    private static int? FindUpcomingLessonForPath(IReadOnlyList<StudyPathCourse> orderedLinks, LearningPathCatalogUserData userData)
    {
        foreach (var link in orderedLinks)
        {
            if (!userData.LessonsOrderedByCourse.TryGetValue(link.CourseId, out var orderedLessons))
                continue;

            var next = FindFirstIncompleteLessonId(orderedLessons, userData.CompletedLessonIds);
            if (next.HasValue)
                return next;
        }

        return null;
    }
}
