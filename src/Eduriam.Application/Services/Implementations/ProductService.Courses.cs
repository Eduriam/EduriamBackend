using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Models.Courses;
using Eduriam.Application.Models.Courses.Catalog;
using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public partial class ProductService
{
    private sealed record PrerequisiteCatalogRow(int CourseId, int PrerequisiteCourseId, string PrerequisiteCourseName);

    private static IReadOnlyList<PreRequisiteModel> MapPrerequisitesForCourse(
        int courseId,
        IReadOnlyDictionary<int, List<PrerequisiteCatalogRow>> prereqByCourseId,
        IReadOnlyDictionary<int, DateTime?> completedAtByPrereqCourseId)
    {
        if (!prereqByCourseId.TryGetValue(courseId, out var rows) || rows.Count == 0)
            return [];

        return rows
            .OrderBy(r => r.PrerequisiteCourseId)
            .Select(r => new PreRequisiteModel
            {
                Id = r.PrerequisiteCourseId,
                CourseName = r.PrerequisiteCourseName,
                CompletedAt = completedAtByPrereqCourseId.GetValueOrDefault(r.PrerequisiteCourseId),
            })
            .ToList();
    }

    private sealed record CourseCatalogUserData(
        Dictionary<int, int> LessonTotalsByCourse,
        Dictionary<int, int> CompletedByCourse,
        Dictionary<int, int> LessonTotalsByChapter,
        Dictionary<int, int> CompletedByChapter,
        HashSet<int> EnrolledCourseIds,
        Dictionary<int, int> CertificateByCourseId,
        HashSet<int> CompletedLessonIds,
        Dictionary<int, List<int>> LessonsOrderedByCourse);

    private async Task<Dictionary<int, CourseCatalogCourseModel>> BuildCourseModelsByProductIdsAsync(List<int> productIds)
    {
        if (productIds.Count == 0)
            return [];

        var prereqRows = await dbContext.CoursePrerequisites
            .AsNoTracking()
            .Where(cp => productIds.Contains(cp.Course.ProductId))
            .Select(cp => new PrerequisiteCatalogRow(cp.CourseId, cp.PrerequisiteCourseId, cp.PrerequisiteCourse.Product!.Name))
            .ToListAsync();

        var prereqByCourseId = prereqRows
            .GroupBy(r => r.CourseId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var courses = await dbContext.Courses
            .AsNoTracking()
            .Where(c => productIds.Contains(c.ProductId))
            .Include(c => c.Product)
            .Include(c => c.Chapters)
            .ToListAsync();

        var byProductId = courses.ToDictionary(c => c.ProductId);
        foreach (var id in productIds)
        {
            if (!byProductId.ContainsKey(id))
                throw new NotFoundException(ErrorCodes.CourseNotFound);
        }

        CourseCatalogUserData? userData = null;
        Dictionary<int, DateTime?> completedAtByPrereqCourseId = [];
        if (currentUserContext.TryGetUserId(out var userId))
        {
            var courseIds = courses.Select(c => c.Id).Distinct().ToList();
            var chapterIds = courses.SelectMany(c => c.Chapters).Select(ch => ch.Id).Distinct().ToList();
            userData = await LoadCourseCatalogUserDataAsync(userId, courseIds, chapterIds);

            var prereqCourseIds = prereqRows.Select(r => r.PrerequisiteCourseId).Distinct().ToList();
            if (prereqCourseIds.Count > 0)
            {
                completedAtByPrereqCourseId = await dbContext.UserCourses
                    .AsNoTracking()
                    .Where(uc => uc.UserId == userId && prereqCourseIds.Contains(uc.CourseId))
                    .Select(uc => new { uc.CourseId, uc.CompletedAt })
                    .ToDictionaryAsync(x => x.CourseId, x => x.CompletedAt);
            }
        }

        var result = new Dictionary<int, CourseCatalogCourseModel>(productIds.Count);
        foreach (var productId in productIds)
        {
            var course = byProductId[productId];
            var model = new CourseCatalogCourseModel
            {
                Id = productId,
                Name = course.Product!.Name,
                ThumbnailUrl = course.Product!.ThumbnailUrl,
                Description = course.Product!.Description,
                Category = course.Product!.Category,
                LogoId = course.Product!.LogoId,
                ShortDescription = course.Product!.ShortDescription,
                Premium = course.Product!.Premium,
                Prerequisites = MapPrerequisitesForCourse(course.Id, prereqByCourseId, completedAtByPrereqCourseId),
                Chapters = MapCourseChapterSummaries(course, userData),
            };

            if (userData is not null)
                ApplyUserStateToCourseModel(model, course.Id, userData);

            result[productId] = model;
        }

        return result;
    }

    private async Task<CourseCatalogUserData> LoadCourseCatalogUserDataAsync(int userId, List<int> courseIds, List<int> chapterIds)
    {
        var lessonTotalsByCourse = await courseProgressComputation.GetLessonCountsByCourseAsync(courseIds);
        var completedByCourse = await courseProgressComputation.GetCompletedLessonCountsByUserAndCoursesAsync(userId, courseIds);
        var lessonTotalsByChapter = await courseProgressComputation.GetLessonCountsByChapterAsync(chapterIds);
        var completedByChapter = await courseProgressComputation.GetCompletedLessonCountsByUserAndChaptersAsync(userId, chapterIds);

        var enrolledCourseIds = await dbContext.UserCourses
            .AsNoTracking()
            .Where(uc => uc.UserId == userId && courseIds.Contains(uc.CourseId))
            .Select(uc => uc.CourseId)
            .ToListAsync();

        var certRows = await (
            from cert in dbContext.Certificates.AsNoTracking()
            join uc in dbContext.UserCourses.AsNoTracking() on cert.UserCourseId equals uc.Id
            where cert.UserId == userId && courseIds.Contains(uc.CourseId)
            select new { cert.Id, uc.CourseId }).ToListAsync();

        var certificateByCourseId = certRows
            .GroupBy(r => r.CourseId)
            .ToDictionary(g => g.Key, g => g.First().Id);

        var completedLessonList = await dbContext.UserLessons
            .AsNoTracking()
            .Where(ul => ul.UserId == userId && ul.IsCompleted && courseIds.Contains(ul.Lesson.Section.Chapter.CourseId))
            .Select(ul => ul.LessonId)
            .ToListAsync();

        var lessonRows = await OrderLessonsForCatalog(
                dbContext.Lessons
                    .AsNoTracking()
                    .Where(l => courseIds.Contains(l.Section.Chapter.CourseId)))
            .Select(l => new { l.Id, CourseId = l.Section.Chapter.CourseId })
            .ToListAsync();

        var lessonsOrderedByCourse = lessonRows
            .GroupBy(r => r.CourseId)
            .ToDictionary(g => g.Key, g => g.Select(r => r.Id).ToList());

        return new CourseCatalogUserData(lessonTotalsByCourse, completedByCourse, lessonTotalsByChapter, completedByChapter,
            enrolledCourseIds.ToHashSet(), certificateByCourseId, completedLessonList.ToHashSet(), lessonsOrderedByCourse);
    }

    private static List<CourseChapterSummaryModel> MapCourseChapterSummaries(Course course, CourseCatalogUserData? userData)
    {
        var orderedChapters = course.Chapters.OrderBy(ch => ch.Order).ToList();
        var list = new List<CourseChapterSummaryModel>(orderedChapters.Count);

        foreach (var ch in orderedChapters)
        {
            int? chProgress = null;
            if (userData is not null)
            {
                var t = userData.LessonTotalsByChapter.GetValueOrDefault(ch.Id);
                var d = userData.CompletedByChapter.GetValueOrDefault(ch.Id);
                chProgress = CourseProgressMath.ToProgressPercent(d, t);
            }

            list.Add(new CourseChapterSummaryModel
            {
                Id = ch.Id,
                Name = ch.Name,
                UserProgress = chProgress,
            });
        }

        return list;
    }

    private static void ApplyUserStateToCourseModel(CourseCatalogCourseModel model, int courseId, CourseCatalogUserData data)
    {
        model.Enrolled = data.EnrolledCourseIds.Contains(courseId);
        var total = data.LessonTotalsByCourse.GetValueOrDefault(courseId);
        var done = data.CompletedByCourse.GetValueOrDefault(courseId);
        model.UserProgress = CourseProgressMath.ToProgressPercent(done, total);

        if (data.CertificateByCourseId.TryGetValue(courseId, out var certId))
            model.UserCertificate = certId;

        if (model.Enrolled != true || !data.LessonsOrderedByCourse.TryGetValue(courseId, out var orderedLessons))
            return;

        model.UpcomingLessonId = FindFirstIncompleteLessonId(orderedLessons, data.CompletedLessonIds);
    }
}
