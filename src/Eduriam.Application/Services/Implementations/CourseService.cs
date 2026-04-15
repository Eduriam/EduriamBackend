using Eduriam.Application.Exceptions;
using Eduriam.Application.Errors;
using Eduriam.Application.Mappers;
using Eduriam.Application.Models.Courses;
using Eduriam.Application.Models.Courses.Catalog;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Eduriam.Data.Extensions;
using Eduriam.Data.Filters;
using Eduriam.Data.Identity;
using Eduriam.Data.Results;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class CourseService(
    AppDbContext dbContext,
    CourseMapper courseMapper,
    ICurrentUserContext currentUserContext) : ICourseService
{
    private async Task<Dictionary<int, IReadOnlyList<PreRequisiteModel>>> LoadPrerequisitesAsync(
        int userId,
        IReadOnlyList<int> courseIds)
    {
        if (courseIds.Count == 0)
            return [];

        var prereqRows = await dbContext.ProductPrerequisites
            .AsNoTracking()
            .Where(cp => courseIds.Contains(cp.ProductId))
            .Select(cp => new { cp.ProductId, PrereqId = cp.PrerequisiteProductId, PrereqName = cp.PrerequisiteProduct.Name })
            .ToListAsync();

        if (prereqRows.Count == 0)
            return [];

        var prereqCourseIds = prereqRows.Select(r => r.PrereqId).Distinct().ToList();
        var completedAtByPrereqCourseId = await dbContext.UserProducts
            .AsNoTracking()
            .Where(up => up.UserId == userId && up.Product.Type == ProductType.Course && prereqCourseIds.Contains(up.ProductId))
            .Select(up => new { CourseId = up.ProductId, up.CompletedAt })
            .ToDictionaryAsync(x => x.CourseId, x => x.CompletedAt);

        return prereqRows
            .GroupBy(r => r.ProductId)
            .ToDictionary(
                g => g.Key,
                g => (IReadOnlyList<PreRequisiteModel>)g
                    .OrderBy(r => r.PrereqId)
                    .Select(r => new PreRequisiteModel
                    {
                        Id = r.PrereqId,
                        ProductName = r.PrereqName,
                        CompletedAt = completedAtByPrereqCourseId.GetValueOrDefault(r.PrereqId),
                    })
                    .ToList());
    }

    public async Task<int> CreateCourseAsync(CourseCreateModel model)
    {
        var course = new Product
        {
            Type = ProductType.Course,
            Name = model.Name,
            Description = model.Description,
            ThumbnailUrl = model.ThumbnailUrl,
            Category = model.Category,
            LogoId = model.LogoId,
            ShortDescription = model.ShortDescription,
            Premium = model.Premium,
        };

        if (model.Tags is { Count: > 0 })
        {
            foreach (var t in model.Tags)
                course.ProductTags.Add(new ProductTag { Dimension = t.Dimension, Value = t.Value });
        }

        if (model.PrerequisiteCourseIds is { Count: > 0 })
        {
            foreach (var prereqId in model.PrerequisiteCourseIds.Distinct())
                course.Prerequisites.Add(new ProductPrerequisite { PrerequisiteProductId = prereqId });
        }

        dbContext.Products.Add(course);
        await dbContext.SaveChangesAsync();

        return course.Id;
    }

    public async Task<PagedResult<ProductBaseModel>> GetProductsAsync(PaginationFilter filter)
    {
        var query = dbContext.Products
            .Where(p => p.Type == ProductType.Course)
            .AsQueryable();

        var pagedCourses = await query.ToPagedResultAsync(filter);

        var courseModels = courseMapper.ToProductModels(pagedCourses.Items).ToList();

        return new PagedResult<ProductBaseModel>(courseModels, pagedCourses.TotalItems, pagedCourses.Page, pagedCourses.PageSize);
    }

    public async Task<PagedResult<ProductBaseModel>> GetRecommendedProductsAsync(PaginationFilter filter)
    {
        var user = await dbContext.Users
            .AsNoTracking()
            .Include(u => u.Preferences)
            .ThenInclude(p => p!.ProductPreferences)
            .FirstOrDefaultAsync(u => u.Id == currentUserContext.UserId);

        var prefs = user?.Preferences?.ProductPreferences;

        var courses = await dbContext.Products
            .AsNoTracking()
            .Where(p => p.Type == ProductType.Course)
            .Include(c => c.ProductTags)
            .ToListAsync();

        var orderedCourses = courses
            .Select(c => (Course: c, Score: CourseRecommendationScoring.ComputeMatchScore(prefs, c.ProductTags)))
            .OrderByDescending(x => x.Score)
            .ThenBy(x => x.Course.Id)
            .Select(x => x.Course);

        var pagedCourses = orderedCourses.ToPagedResult(filter);
        var courseModels = courseMapper.ToProductModels(pagedCourses.Items).ToList();

        var prereqByCourseId = await LoadPrerequisitesAsync(currentUserContext.UserId, pagedCourses.Items.Select(c => c.Id).ToList());
        foreach (var model in courseModels)
            model.Prerequisites = prereqByCourseId.GetValueOrDefault(model.Id) ?? [];

        return new PagedResult<ProductBaseModel>(courseModels, pagedCourses.TotalItems, pagedCourses.Page, pagedCourses.PageSize);
    }

    public async Task<Product?> GetCourseByIdAsync(int courseId)
    {
        return await dbContext.Products
            .Include(c => c.ProductTags)
            .FirstOrDefaultAsync(c => c.Id == courseId && c.Type == ProductType.Course);
    }

    public async Task<CourseChapterModel> GetCourseChapterAsync(int courseId, int chapterId)
    {
        var chapter = await dbContext.Chapters
            .AsNoTracking()
            .Include(c => c.Sections)
            .ThenInclude(s => s.Lessons)
            .FirstOrDefaultAsync(c => c.Id == chapterId && c.CourseId == courseId)
            ?? throw new NotFoundException(ErrorCodes.Courses.ChapterNotFound);

        var userId = currentUserContext.UserId;
        var pathIdsForCourse = dbContext.StudyPathProducts
            .AsNoTracking()
            .Where(spc => spc.ProductId == courseId)
            .Select(spc => spc.ParentProductId);

        var isEnrolled = await dbContext.UserProducts
            .AsNoTracking()
            .AnyAsync(up => up.UserId == userId && (
                (up.Product.Type == ProductType.Course && up.ProductId == courseId)
                || (up.Product.Type == ProductType.StudyPath && pathIdsForCourse.Contains(up.ProductId))));

        if (!isEnrolled)
        {
            return MapChapterWithProgress(chapter, completedIds: [], upcomingLessonId: null, enrolled: false);
        }

        var completedIds = await dbContext.UserLessons
            .Where(ul => ul.UserId == userId && ul.IsCompleted && ul.Lesson.Section.Chapter.CourseId == courseId)
            .Select(ul => ul.LessonId)
            .ToListAsync();

        var completedSet = completedIds.ToHashSet();
        var upcomingLesson = await dbContext.Lessons
            .Where(l => l.Section.Chapter.CourseId == courseId && !completedSet.Contains(l.Id))
            .OrderByCourseStructure()
            .FirstOrDefaultAsync();

        return MapChapterWithProgress(chapter, completedSet, upcomingLesson?.Id, enrolled: true);
    }

    public async Task UpdateCourseAsync(int courseId, CourseUpdateModel model)
    {
        var course = await dbContext.Products
            .Include(c => c.ProductTags)
            .Include(c => c.Prerequisites)
            .FirstOrDefaultAsync(c => c.Id == courseId && c.Type == ProductType.Course)
            ?? throw new NotFoundException(ErrorCodes.Courses.CourseNotFound);

        course.Type = ProductType.Course;
        course.Name = model.Name;
        course.Description = model.Description;
        course.ThumbnailUrl = model.ThumbnailUrl;
        course.Category = model.Category;
        course.LogoId = model.LogoId;
        course.ShortDescription = model.ShortDescription;
        course.Premium = model.Premium;

        if (model.Tags is not null)
        {
        course.ProductTags.Clear();
        foreach (var t in model.Tags)
                course.ProductTags.Add(new ProductTag { Dimension = t.Dimension, Value = t.Value });
        }

        course.Prerequisites.Clear();
        if (model.PrerequisiteCourseIds is { Count: > 0 })
        {
            foreach (var prereqId in model.PrerequisiteCourseIds.Distinct())
                course.Prerequisites.Add(new ProductPrerequisite { ProductId = courseId, PrerequisiteProductId = prereqId });
        }

        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteCourseAsync(int courseId)
    {
        var course = await dbContext.Products.FirstOrDefaultAsync(c => c.Id == courseId && c.Type == ProductType.Course);

        if (course is null)
        {
            return;
        }

        if (await dbContext.Chapters.AnyAsync(ch => ch.CourseId == courseId)
            || await dbContext.UserProducts.AnyAsync(up => up.ProductId == courseId)
            || await dbContext.StudyPathProducts.AnyAsync(spc => spc.ProductId == courseId))
        {
            throw new HandledException(ErrorCodes.Courses.CourseDeleteHasDependencies);
        }

        dbContext.Products.Remove(course);
        await dbContext.SaveChangesAsync();
    }

    private static CourseChapterModel MapChapterWithProgress(
        Chapter chapter,
        HashSet<int> completedIds,
        int? upcomingLessonId,
        bool enrolled)
    {
        var sections = chapter.Sections
            .OrderBy(s => s.Order)
            .Select(s => new ChapterSectionModel
            {
                Id = s.Id,
                Name = s.Name,
                Lessons = s.Lessons
                    .OrderBy(l => l.Order)
                    .Select(l => new ChapterLessonModel
                    {
                        Id = l.Id,
                        Name = l.Name,
                        ThumbnailUrl = l.ThumbnailUrl,
                        Completed = enrolled && completedIds.Contains(l.Id),
                        Upcoming = enrolled && upcomingLessonId == l.Id,
                    })
                    .ToList(),
            })
            .ToList();

        return new CourseChapterModel
        {
            Id = chapter.Id,
            Name = chapter.Name,
            Sections = sections,
        };
    }
}
