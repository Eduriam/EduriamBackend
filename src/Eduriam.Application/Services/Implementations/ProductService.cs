using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Models.Courses;
using Eduriam.Application.Models.Courses.Catalog;
using Eduriam.Application.Models.Users.Patch;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Eduriam.Data.Extensions;
using Eduriam.Data.Filters;
using Eduriam.Data.Identity;
using Eduriam.Data.Results;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class ProductService(AppDbContext dbContext, ICourseProgressComputation courseProgressComputation,
    ICurrentUserContext currentUserContext) : IProductService
{
    private sealed record CatalogSortRow(ProductType Type, int Id, string Name);

    public async Task<PagedResult<ProductModelBase>> GetCatalogAsync(PaginationFilter filter)
    {
        var baseQuery = dbContext.Products
            .AsNoTracking()
            .Select(p => new CatalogSortRow(
                p.Type,
                p.Id,
                p.Name));

        var pagedResult = await baseQuery
            .OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(r => r.Type)
            .ThenBy(r => r.Id)
            .ToPagedResultAsync(filter);

        var courseStudyProductIds = pagedResult.Items.Where(r => r.Type == ProductType.Course)
            .Select(r => r.Id)
            .ToList();
        var pathStudyProductIds = pagedResult.Items.Where(r => r.Type == ProductType.StudyPath)
            .Select(r => r.Id)
            .ToList();

        var courseModels = await BuildCourseModelsByProductIdsAsync(courseStudyProductIds);
        var pathModels = await BuildStudyPathModelsByProductIdsAsync(pathStudyProductIds);

        var items = new List<ProductModelBase>(pagedResult.Items.Count);
        foreach (var row in pagedResult.Items)
        {
            items.Add(row.Type == ProductType.Course
                ? courseModels[row.Id]
                : pathModels[row.Id]);
        }

        return new PagedResult<ProductModelBase>(items, pagedResult.TotalItems, filter.Page, filter.PageSize);
    }

    public async Task<ProductModelBase> GetByIdAsync(int productId)
    {
        var product = await dbContext.Products
            .AsNoTracking()
            .Select(p => new { p.Id, p.Type })
            .FirstOrDefaultAsync(p => p.Id == productId);

        if (product is null)
            throw new NotFoundException(ErrorCodes.ProductNotFound);

        return product.Type == ProductType.Course
            ? (await BuildCourseModelsByProductIdsAsync([productId]))[productId]
            : (await BuildStudyPathModelsByProductIdsAsync([productId]))[productId];
    }

    public async Task<IReadOnlyList<ProductModelBase>> GetMyProductsAsync()
    {
        var userId = currentUserContext.UserId;

        var productIds = await dbContext.UserProducts
            .AsNoTracking()
            .Where(up => up.UserId == userId)
            .Select(up => up.ProductId)
            .Distinct()
            .OrderBy(id => id)
            .ToListAsync();

        var models = new List<ProductModelBase>(productIds.Count);
        foreach (var productId in productIds)
            models.Add(await GetByIdAsync(productId));

        return models;
    }

    public async Task EnrollMeInProductAsync(int productId)
    {
        var product = await dbContext.Products
            .AsNoTracking()
            .Select(p => new { p.Id, p.Type })
            .FirstOrDefaultAsync(p => p.Id == productId)
            ?? throw new NotFoundException(ErrorCodes.ProductNotFound);

        if (product.Type == ProductType.Course)
        {
            var courseId = await dbContext.Courses
                .AsNoTracking()
                .Where(c => c.ProductId == productId)
                .Select(c => c.Id)
                .FirstOrDefaultAsync();

            if (courseId == 0)
                throw new NotFoundException(ErrorCodes.CourseNotFound);

            await EnrollMeInCourseAsync(productId, courseId);
            return;
        }

        var studyPathId = await dbContext.StudyPaths
            .AsNoTracking()
            .Where(sp => sp.ProductId == productId)
            .Select(sp => sp.Id)
            .FirstOrDefaultAsync();

        if (studyPathId == 0)
            throw new NotFoundException(ErrorCodes.StudyPathNotFound);

        var userId = currentUserContext.UserId;
        if (await dbContext.UserProducts.AnyAsync(up => up.UserId == userId && up.ProductId == productId))
            return;

        dbContext.UserProducts.Add(new UserProduct
        {
            UserId = userId,
            ProductId = productId,
            StudyPathId = studyPathId,
            StudyMode = CourseStudyMode.Learn
        });

        await dbContext.SaveChangesAsync();
    }

    public async Task UnenrollMeFromProductAsync(int productId)
    {
        var product = await dbContext.Products
            .AsNoTracking()
            .Select(p => new { p.Id, p.Type })
            .FirstOrDefaultAsync(p => p.Id == productId)
            ?? throw new NotFoundException(ErrorCodes.ProductNotFound);

        if (product.Type == ProductType.Course)
        {
            var courseId = await dbContext.Courses
                .AsNoTracking()
                .Where(c => c.ProductId == productId)
                .Select(c => c.Id)
                .FirstOrDefaultAsync();

            if (courseId == 0)
                return;

            await UnenrollMeFromCourseAsync(productId, courseId);
            return;
        }

        var userId = currentUserContext.UserId;
        var row = await dbContext.UserProducts
            .FirstOrDefaultAsync(up => up.UserId == userId && up.ProductId == productId);

        if (row is null)
            return;

        dbContext.UserProducts.Remove(row);
        await dbContext.SaveChangesAsync();
    }

    public async Task ChangeMyProductAsync(int productId, ChangeUserCoursePatchModel patch)
    {
        var product = await dbContext.Products
            .AsNoTracking()
            .Select(p => new { p.Id, p.Type })
            .FirstOrDefaultAsync(p => p.Id == productId)
            ?? throw new NotFoundException(ErrorCodes.ProductNotFound);

        if (product.Type == ProductType.Course)
        {
            var courseId = await dbContext.Courses
                .AsNoTracking()
                .Where(c => c.ProductId == productId)
                .Select(c => c.Id)
                .FirstOrDefaultAsync();

            if (courseId == 0)
                throw new NotFoundException(ErrorCodes.CourseNotFound);

            await ChangeMyCourseAsync(productId, courseId, patch);
            return;
        }

        var studyPathId = await dbContext.StudyPaths
            .AsNoTracking()
            .Where(sp => sp.ProductId == productId)
            .Select(sp => sp.Id)
            .FirstOrDefaultAsync();

        if (studyPathId == 0)
            throw new NotFoundException(ErrorCodes.StudyPathNotFound);

        var userId = currentUserContext.UserId;
        var enrollment = await dbContext.UserProducts
            .FirstOrDefaultAsync(up => up.UserId == userId && up.ProductId == productId && up.StudyPathId == studyPathId)
            ?? throw new NotFoundException(ErrorCodes.EnrollmentNotFound);

        if (!patch.StudyMode.HasValue)
            return;

        var mode = patch.StudyMode.Value
            ?? throw new HandledException(ErrorCodes.ValidationFailed);

        enrollment.StudyMode = mode;

        await dbContext.SaveChangesAsync();
    }

    private async Task EnrollMeInCourseAsync(int productId, int courseId)
    {
        var userId = currentUserContext.UserId;

        if (!await dbContext.Courses.AnyAsync(c => c.Id == courseId))
            throw new NotFoundException(ErrorCodes.CourseNotFound);

        if (await dbContext.UserProducts.AnyAsync(up => up.UserId == userId && up.ProductId == productId))
            return;

        dbContext.UserProducts.Add(new UserProduct
        {
            UserId = userId,
            ProductId = productId,
            CourseId = courseId,
            StudyMode = CourseStudyMode.Learn
        });
        await dbContext.SaveChangesAsync();
    }

    private async Task UnenrollMeFromCourseAsync(int productId, int courseId)
    {
        var userId = currentUserContext.UserId;

        var enrollment = await dbContext.UserProducts
            .FirstOrDefaultAsync(up => up.UserId == userId && up.ProductId == productId && up.CourseId == courseId);

        if (enrollment is null)
            return;

        dbContext.UserProducts.Remove(enrollment);
        await dbContext.SaveChangesAsync();
    }

    private async Task ChangeMyCourseAsync(int productId, int courseId, ChangeUserCoursePatchModel patch)
    {
        var userId = currentUserContext.UserId;

        var enrollment = await dbContext.UserProducts
            .FirstOrDefaultAsync(up => up.UserId == userId && up.ProductId == productId && up.CourseId == courseId)
                ?? throw new NotFoundException(ErrorCodes.EnrollmentNotFound);

        if (!patch.StudyMode.HasValue)
            return;

        var mode = patch.StudyMode.Value
            ?? throw new HandledException(ErrorCodes.ValidationFailed);

        enrollment.StudyMode = mode;
        await dbContext.SaveChangesAsync();
    }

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

    private sealed record CourseUserData(
        Dictionary<int, int> LessonTotalsByCourse,
        Dictionary<int, int> CompletedByCourse,
        Dictionary<int, int> LessonTotalsByChapter,
        Dictionary<int, int> CompletedByChapter,
        HashSet<int> EnrolledCourseIds,
        Dictionary<int, int> CertificateByCourseId,
        HashSet<int> CompletedLessonIds,
        Dictionary<int, List<int>> LessonsOrderedByCourse);

    private async Task<Dictionary<int, ProductCourseModel>> BuildCourseModelsByProductIdsAsync(List<int> productIds)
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

        CourseUserData? userData = null;
        Dictionary<int, DateTime?> completedAtByPrereqCourseId = [];
        if (currentUserContext.TryGetUserId(out var userId))
        {
            var courseIds = courses.Select(c => c.Id).Distinct().ToList();
            var chapterIds = courses.SelectMany(c => c.Chapters).Select(ch => ch.Id).Distinct().ToList();
            userData = await LoadCourseCatalogUserDataAsync(userId, courseIds, chapterIds);

            var prereqCourseIds = prereqRows.Select(r => r.PrerequisiteCourseId).Distinct().ToList();
            if (prereqCourseIds.Count > 0)
            {
                completedAtByPrereqCourseId = await dbContext.UserProducts
                    .AsNoTracking()
                    .Where(up => up.UserId == userId && up.CourseId.HasValue && prereqCourseIds.Contains(up.CourseId.Value))
                    .Select(up => new { CourseId = up.CourseId!.Value, up.CompletedAt })
                    .ToDictionaryAsync(x => x.CourseId, x => x.CompletedAt);
            }
        }

        var result = new Dictionary<int, ProductCourseModel>(productIds.Count);
        foreach (var productId in productIds)
        {
            var course = byProductId[productId];
            var model = new ProductCourseModel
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

    private async Task<CourseUserData> LoadCourseCatalogUserDataAsync(int userId, List<int> courseIds, List<int> chapterIds)
    {
        var lessonTotalsByCourse = await courseProgressComputation.GetLessonCountsByCourseAsync(courseIds);
        var completedByCourse = await courseProgressComputation.GetCompletedLessonCountsByUserAndCoursesAsync(userId, courseIds);
        var lessonTotalsByChapter = await courseProgressComputation.GetLessonCountsByChapterAsync(chapterIds);
        var completedByChapter = await courseProgressComputation.GetCompletedLessonCountsByUserAndChaptersAsync(userId, chapterIds);

        var enrolledCourseIds = await dbContext.UserProducts
            .AsNoTracking()
            .Where(up => up.UserId == userId && up.CourseId.HasValue && courseIds.Contains(up.CourseId.Value))
            .Select(up => up.CourseId!.Value)
            .ToListAsync();

        var certRows = await (
            from cert in dbContext.Certificates.AsNoTracking()
            join up in dbContext.UserProducts.AsNoTracking() on cert.UserProductId equals up.Id
            where cert.UserId == userId && up.CourseId.HasValue && courseIds.Contains(up.CourseId.Value)
            select new { cert.Id, CourseId = up.CourseId!.Value }).ToListAsync();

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

        return new CourseUserData(lessonTotalsByCourse, completedByCourse, lessonTotalsByChapter, completedByChapter,
            enrolledCourseIds.ToHashSet(), certificateByCourseId, completedLessonList.ToHashSet(), lessonsOrderedByCourse);
    }

    private static List<CourseChapterSummaryModel> MapCourseChapterSummaries(Course course, CourseUserData? userData)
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

    private static void ApplyUserStateToCourseModel(ProductCourseModel model, int courseId, CourseUserData data)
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

    private sealed record StudyPathUserData(
        Dictionary<int, int> LessonTotalsByCourse,
        Dictionary<int, int> CompletedByCourse,
        HashSet<int> CompletedLessonIds,
        Dictionary<int, List<int>> LessonsOrderedByCourse);

    private async Task<Dictionary<int, CourseCatalogLearningPathModel>> BuildStudyPathModelsByProductIdsAsync(List<int> productIds)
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

        StudyPathUserData? userData = null;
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

    private async Task<StudyPathUserData> LoadLearningPathCatalogUserDataAsync(int userId, List<int> memberCourseIds)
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
                        l.Section.Chapter.CourseId
                    })
                    .ToListAsync();

        var lessonsOrderedByCourse = lessonOrderRows
            .GroupBy(r => r.CourseId)
            .ToDictionary(g => g.Key, g => g.Select(r => r.Id).ToList());

        return new StudyPathUserData(lessonTotalsByCourse, completedByCourse, completedPathLessons.ToHashSet(), lessonsOrderedByCourse);
    }

    private static CourseCatalogLearningPathModel MapStudyPathToCatalogModel(
        StudyPath path,
        int productId,
        bool hasUser,
        StudyPathUserData? userData)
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

        var summaries = new List<StudyPathCourseSummaryModel>(orderedLinks.Count);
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

            summaries.Add(new StudyPathCourseSummaryModel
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

    private static int? FindUpcomingLessonForPath(IReadOnlyList<StudyPathCourse> orderedLinks, StudyPathUserData userData)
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
