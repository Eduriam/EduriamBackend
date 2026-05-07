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

    public async Task<PagedResult<ProductBaseModel>> GetCatalogAsync(PaginationFilter filter)
    {
        var baseQuery = dbContext.Products
            .AsNoTracking()
            .OrderBy(p => p.Name.ToLower())
            .ThenBy(p => p.Type)
            .ThenBy(p => p.Id)
            .Select(p => new CatalogSortRow(
                p.Type,
                p.Id,
                p.Name));

        var pagedResult = await baseQuery.ToPagedResultAsync(filter);

        var courseStudyProductIds = pagedResult.Items.Where(r => r.Type == ProductType.Course)
            .Select(r => r.Id)
            .ToList();
        var pathStudyProductIds = pagedResult.Items.Where(r => r.Type == ProductType.StudyPath)
            .Select(r => r.Id)
            .ToList();

        var courseModels = await BuildCourseModelsByProductIdsAsync(courseStudyProductIds);
        var pathModels = await BuildStudyPathModelsByProductIdsAsync(pathStudyProductIds);

        var items = new List<ProductBaseModel>(pagedResult.Items.Count);
        foreach (var row in pagedResult.Items)
        {
            items.Add(row.Type == ProductType.Course
                ? courseModels[row.Id]
                : pathModels[row.Id]);
        }

        return new PagedResult<ProductBaseModel>(items, pagedResult.TotalItems, filter.Page, filter.PageSize);
    }

    public async Task<ProductBaseModel> GetByIdAsync(int productId)
    {
        var models = await GetByIdsAsync([productId]);

        if (models.Count == 0)
            throw new NotFoundException(ErrorCodes.Courses.ProductNotFound);

        return models[0];
    }

    public async Task<IReadOnlyList<ProductBaseModel>> GetByIdsAsync(IReadOnlyList<int> productIds)
    {
        if (productIds.Count == 0)
            return [];

        var typeByProductId = await dbContext.Products
            .AsNoTracking()
            .Where(p => productIds.Contains(p.Id))
            .Select(p => new { p.Id, p.Type })
            .ToDictionaryAsync(p => p.Id, p => p.Type);

        var courseIds = productIds.Where(id => typeByProductId.GetValueOrDefault(id) == ProductType.Course).ToList();
        var pathIds = productIds.Where(id => typeByProductId.GetValueOrDefault(id) == ProductType.StudyPath).ToList();

        var courseModels = await BuildCourseModelsByProductIdsAsync(courseIds);
        var pathModels = await BuildStudyPathModelsByProductIdsAsync(pathIds);

        var result = new List<ProductBaseModel>(productIds.Count);
        foreach (var id in productIds)
        {
            if (courseModels.TryGetValue(id, out var courseModel))
                result.Add(courseModel);
            else if (pathModels.TryGetValue(id, out var pathModel))
                result.Add(pathModel);
        }

        return result;
    }

    public async Task<IReadOnlyList<ProductBaseModel>> GetMyProductsAsync()
    {
        var userId = currentUserContext.UserId;

        var productIds = await dbContext.UserProducts
            .AsNoTracking()
            .Where(up => up.UserId == userId)
            .Select(up => up.ProductId)
            .Distinct()
            .OrderBy(id => id)
            .ToListAsync();

        return await GetByIdsAsync(productIds);
    }

    public async Task EnrollMeInProductAsync(int productId)
    {
        var product = await dbContext.Products
            .AsNoTracking()
            .Select(p => new { p.Id, p.Type })
            .FirstOrDefaultAsync(p => p.Id == productId)
            ?? throw new NotFoundException(ErrorCodes.Courses.ProductNotFound);

        var userId = currentUserContext.UserId;
        if (await dbContext.UserProducts.AnyAsync(up => up.UserId == userId && up.ProductId == productId))
            return;

        if (product.Type is not (ProductType.Course or ProductType.StudyPath))
            throw new HandledException(ErrorCodes.Common.ValidationFailed);

        dbContext.UserProducts.Add(new UserProduct
        {
            UserId = userId,
            ProductId = productId,
            StudyMode = CourseStudyMode.Learn
        });

        await dbContext.SaveChangesAsync();
    }

    public async Task UnenrollMeFromProductAsync(int productId)
    {
        if (!await dbContext.Products.AnyAsync(x => x.Id == productId))
            throw new NotFoundException(ErrorCodes.Courses.ProductNotFound);

        var row = await dbContext.UserProducts.FirstOrDefaultAsync(up => up.UserId == currentUserContext.UserId
            && up.ProductId == productId);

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
            ?? throw new NotFoundException(ErrorCodes.Courses.ProductNotFound);

        var userId = currentUserContext.UserId;
        var enrollment = await dbContext.UserProducts
            .FirstOrDefaultAsync(up => up.UserId == userId && up.ProductId == productId)
            ?? throw new NotFoundException(ErrorCodes.Courses.EnrollmentNotFound);

        if (!patch.StudyMode.HasValue)
            return;

        if (product.Type is not (ProductType.Course or ProductType.StudyPath))
            throw new HandledException(ErrorCodes.Common.ValidationFailed);

        var mode = patch.StudyMode.Value
            ?? throw new HandledException(ErrorCodes.Common.ValidationFailed);

        enrollment.StudyMode = mode;

        await dbContext.SaveChangesAsync();
    }

    private sealed record PrerequisiteCatalogRow(int ProductId, int PrerequisiteProductId, string PrerequisiteProductName);

    private static List<PreRequisiteModel> MapPrerequisitesForProduct(int productId,
        IReadOnlyDictionary<int, List<PrerequisiteCatalogRow>> prereqByProductId,
        IReadOnlyDictionary<int, DateTime?> completedAtByPrerequisiteProductId)
    {
        if (!prereqByProductId.TryGetValue(productId, out var rows) || rows.Count == 0)
            return [];

        return rows
            .OrderBy(r => r.PrerequisiteProductId)
            .Select(r => new PreRequisiteModel
            {
                Id = r.PrerequisiteProductId,
                ProductName = r.PrerequisiteProductName,
                CompletedAt = completedAtByPrerequisiteProductId.GetValueOrDefault(r.PrerequisiteProductId),
            })
            .ToList();
    }

    private sealed record CourseUserData(
        Dictionary<int, int> LessonTotalsByCourse,
        Dictionary<int, int> CompletedByCourse,
        Dictionary<int, int> LessonTotalsByChapter,
        Dictionary<int, int> CompletedByChapter,
        HashSet<int> EnrolledCourseIds,
        Dictionary<int, CourseStudyMode> StudyModeByCourseId,
        Dictionary<int, int> CertificateByCourseId,
        HashSet<int> CompletedLessonIds,
        Dictionary<int, List<int>> LessonsOrderedByCourse);

    private async Task<Dictionary<int, ProductCourseModel>> BuildCourseModelsByProductIdsAsync(List<int> productIds)
    {
        if (productIds.Count == 0)
            return [];

        var prereqRows = await dbContext.ProductPrerequisites
            .AsNoTracking()
            .Where(cp => productIds.Contains(cp.ProductId))
            .Select(cp => new PrerequisiteCatalogRow(cp.ProductId, cp.PrerequisiteProductId, cp.PrerequisiteProduct.Name))
            .ToListAsync();

        var prereqByProductId = prereqRows
            .GroupBy(r => r.ProductId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var courses = await dbContext.Products
            .AsNoTracking()
            .Where(c => productIds.Contains(c.Id) && c.Type == ProductType.Course)
            .Include(c => c.Chapters)
            .ToListAsync();

        var byProductId = courses.ToDictionary(c => c.Id);

        if (productIds.Any(id => !byProductId.ContainsKey(id)))
            throw new NotFoundException(ErrorCodes.Courses.CourseNotFound);

        CourseUserData? userData = null;
        Dictionary<int, DateTime?> completedAtByPrerequisiteProductId = [];

        if (currentUserContext.TryGetUserId(out var userId))
        {
            var courseIds = courses.Select(c => c.Id)
                .Distinct()
                .ToList();
            var chapterIds = courses.SelectMany(c => c.Chapters)
                .Select(ch => ch.Id)
                .Distinct()
                .ToList();
            userData = await LoadCourseCatalogUserDataAsync(userId, courseIds, chapterIds);

            var prerequisiteProductIds = prereqRows.Select(r => r.PrerequisiteProductId).Distinct().ToList();
            if (prerequisiteProductIds.Count > 0)
            {
                completedAtByPrerequisiteProductId = await dbContext.UserProducts
                    .AsNoTracking()
                    .Where(up => up.UserId == userId && up.Product.Type == ProductType.Course
                        && prerequisiteProductIds.Contains(up.ProductId))
                    .Select(up => new { up.ProductId, up.CompletedAt })
                    .ToDictionaryAsync(x => x.ProductId, x => x.CompletedAt);
            }
        }

        var result = new Dictionary<int, ProductCourseModel>(productIds.Count);
        foreach (var productId in productIds)
        {
            var product = byProductId[productId];
            var model = new ProductCourseModel
            {
                Id = productId,
                Name = product.Name,
                ThumbnailUrl = product.ThumbnailUrl,
                Description = product.Description,
                Category = product.Category,
                LogoId = product.LogoId,
                ShortDescription = product.ShortDescription,
                Premium = product.Premium,
                Prerequisites = MapPrerequisitesForProduct(product.Id, prereqByProductId, completedAtByPrerequisiteProductId),
                Chapters = MapCourseChapterSummaries(product, userData),
            };

            if (userData is not null)
                ApplyUserStateToCourseModel(model, product.Id, userData);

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
            .Where(up => up.UserId == userId && up.Product.Type == ProductType.Course && courseIds.Contains(up.ProductId))
            .Select(up => up.ProductId)
            .ToListAsync();
        var studyModeByCourseId = await dbContext.UserProducts
            .AsNoTracking()
            .Where(up => up.UserId == userId && up.Product.Type == ProductType.Course && courseIds.Contains(up.ProductId))
            .ToDictionaryAsync(up => up.ProductId, up => up.StudyMode);

        var certRows = await (
            from cert in dbContext.Certificates.AsNoTracking()
            join up in dbContext.UserProducts.AsNoTracking() on cert.UserProductId equals up.Id
            where cert.UserId == userId && up.Product.Type == ProductType.Course && courseIds.Contains(up.ProductId)
            select new { cert.Id, CourseId = up.ProductId }).ToListAsync();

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
            .Select(l => new { l.Id, l.Section.Chapter.CourseId })
            .ToListAsync();

        var lessonsOrderedByCourse = lessonRows
            .GroupBy(r => r.CourseId)
            .ToDictionary(g => g.Key, g => g.Select(r => r.Id).ToList());

        return new CourseUserData(lessonTotalsByCourse, completedByCourse, lessonTotalsByChapter, completedByChapter,
            enrolledCourseIds.ToHashSet(), studyModeByCourseId, certificateByCourseId, completedLessonList.ToHashSet(), lessonsOrderedByCourse);
    }

    private static List<CourseChapterSummaryModel> MapCourseChapterSummaries(Product course, CourseUserData? userData)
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
        model.StudyMode = data.StudyModeByCourseId.TryGetValue(courseId, out var studyMode)
            ? studyMode
            : null;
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
        Dictionary<int, CourseStudyMode> StudyModeByPathId,
        HashSet<int> CompletedLessonIds,
        Dictionary<int, List<int>> LessonsOrderedByCourse);

    private async Task<Dictionary<int, ProductLearningPathModel>> BuildStudyPathModelsByProductIdsAsync(List<int> productIds)
    {
        if (productIds.Count == 0)
            return [];

        var paths = await dbContext.Products
            .AsNoTracking()
            .Where(p => productIds.Contains(p.Id) && p.Type == ProductType.StudyPath)
            .Include(p => p.PathItems)
            .ThenInclude(spc => spc.MemberProduct)
            .ToListAsync();

        var byProductId = paths.ToDictionary(p => p.Id);

        if (productIds.Any(id => !byProductId.ContainsKey(id)))
            throw new NotFoundException(ErrorCodes.Courses.StudyPathNotFound);

        var hasUser = currentUserContext.TryGetUserId(out var userId);
        var memberProductIds = paths
            .SelectMany(p => p.PathItems.OrderBy(spc => spc.Order).Select(spc => spc.ProductId))
            .Distinct()
            .ToList();

        StudyPathUserData? userData = null;
        if (hasUser && memberProductIds.Count > 0)
            userData = await LoadLearningPathCatalogUserDataAsync(userId, memberProductIds, productIds);

        var result = new Dictionary<int, ProductLearningPathModel>(productIds.Count);
        foreach (var productId in productIds)
        {
            var path = byProductId[productId];
            result[productId] = MapStudyPathToCatalogModel(path, productId, hasUser, userData);
        }

        return result;
    }

    private async Task<StudyPathUserData> LoadLearningPathCatalogUserDataAsync(int userId, List<int> memberCourseIds, List<int> pathProductIds)
    {
        var lessonTotalsByCourse = await courseProgressComputation.GetLessonCountsByCourseAsync(memberCourseIds);
        var completedByCourse = await courseProgressComputation.GetCompletedLessonCountsByUserAndCoursesAsync(userId, memberCourseIds);
        var studyModeByPathId = await dbContext.UserProducts
            .AsNoTracking()
            .Where(up => up.UserId == userId && up.Product.Type == ProductType.StudyPath && pathProductIds.Contains(up.ProductId))
            .ToDictionaryAsync(up => up.ProductId, up => up.StudyMode);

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

        return new StudyPathUserData(lessonTotalsByCourse, completedByCourse, studyModeByPathId, completedPathLessons.ToHashSet(), lessonsOrderedByCourse);
    }

    private static ProductLearningPathModel MapStudyPathToCatalogModel(Product path, int productId, bool hasUser,
        StudyPathUserData? userData)
    {
        var orderedLinks = path.PathItems.OrderBy(spc => spc.Order).ToList();
        var model = new ProductLearningPathModel
        {
            Id = productId,
            Name = path.Name,
            ThumbnailUrl = path.ThumbnailUrl,
            Description = path.Description,
            Category = path.Category,
            LogoId = path.LogoId,
            ShortDescription = path.ShortDescription,
            Premium = path.Premium,
            Enrolled = hasUser
                ? false
                : null,
            UserCertificate = null,
        };

        var summaries = new List<ProductMemberSummaryModel>(orderedLinks.Count);
        var sumTotal = 0;
        var sumDone = 0;
        foreach (var link in orderedLinks)
        {
            var memberProduct = link.MemberProduct;
            int? memberProgress = null;
            if (userData is not null)
            {
                var t = userData.LessonTotalsByCourse.GetValueOrDefault(memberProduct.Id);
                var d = userData.CompletedByCourse.GetValueOrDefault(memberProduct.Id);
                memberProgress = CourseProgressMath.ToProgressPercent(d, t);
                sumTotal += t;
                sumDone += d;
            }

            summaries.Add(new ProductMemberSummaryModel
            {
                Id = memberProduct.Id,
                Name = memberProduct.Name,
                Premium = memberProduct.Premium,
                UserProgress = memberProgress,
            });
        }

        model.MemberProducts = summaries;

        if (hasUser)
            model.UserProgress = CourseProgressMath.ToProgressPercent(sumDone, sumTotal);

        if (userData is not null)
        {
            model.StudyMode = userData.StudyModeByPathId.TryGetValue(productId, out var studyMode)
                ? studyMode
                : null;
            model.UpcomingLessonId = FindUpcomingLessonForPath(orderedLinks, userData);
        }

        return model;
    }

    private static int? FindUpcomingLessonForPath(IReadOnlyList<StudyPathProduct> orderedLinks, StudyPathUserData userData)
    {
        foreach (var link in orderedLinks)
        {
            if (!userData.LessonsOrderedByCourse.TryGetValue(link.ProductId, out var orderedLessons))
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
