using Eduriam.Application.Exceptions;
using Eduriam.Application.Errors;
using Eduriam.Application.Mappers;
using Eduriam.Application.Models.Courses;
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

        var prereqRows = await dbContext.CoursePrerequisites
            .AsNoTracking()
            .Where(cp => courseIds.Contains(cp.CourseId))
            .Select(cp => new { cp.CourseId, PrereqId = cp.PrerequisiteCourseId, PrereqName = cp.PrerequisiteCourse.Product!.Name })
            .ToListAsync();

        if (prereqRows.Count == 0)
            return [];

        var prereqCourseIds = prereqRows.Select(r => r.PrereqId).Distinct().ToList();
        var completedAtByPrereqCourseId = await dbContext.UserProducts
            .AsNoTracking()
            .Where(up => up.UserId == userId && up.CourseId.HasValue && prereqCourseIds.Contains(up.CourseId.Value))
            .Select(up => new { CourseId = up.CourseId!.Value, up.CompletedAt })
            .ToDictionaryAsync(x => x.CourseId, x => x.CompletedAt);

        return prereqRows
            .GroupBy(r => r.CourseId)
            .ToDictionary(
                g => g.Key,
                g => (IReadOnlyList<PreRequisiteModel>)g
                    .OrderBy(r => r.PrereqId)
                    .Select(r => new PreRequisiteModel
                    {
                        Id = r.PrereqId,
                        CourseName = r.PrereqName,
                        CompletedAt = completedAtByPrereqCourseId.GetValueOrDefault(r.PrereqId),
                    })
                    .ToList());
    }

    public async Task<int> CreateCourseAsync(CourseCreateModel model)
    {
        var product = new Product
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

        var course = new Course
        {
            Product = product,
        };

        if (model.Tags is { Count: > 0 })
        {
            foreach (var t in model.Tags)
                course.CourseTags.Add(new CourseTag { Dimension = t.Dimension, Value = t.Value });
        }

        if (model.PrerequisiteCourseIds is { Count: > 0 })
        {
            foreach (var prereqId in model.PrerequisiteCourseIds.Distinct())
                course.Prerequisites.Add(new CoursePrerequisite { PrerequisiteCourseId = prereqId });
        }

        dbContext.Courses.Add(course);
        await dbContext.SaveChangesAsync();
        return course.Id;
    }

    public async Task<PagedResult<GetCourseModel>> GetCoursesAsync(PaginationFilter filter)
    {
        var query = dbContext.Courses
            .Include(c => c.Product)
            .AsQueryable();

        var pagedCourses = await query.ToPagedResultAsync(filter);

        var courseModels = courseMapper.ToGetCourseModels(pagedCourses.Items).ToList();

        return new PagedResult<GetCourseModel>(
            courseModels,
            pagedCourses.TotalItems,
            pagedCourses.Page,
            pagedCourses.PageSize);
    }

    public async Task<PagedResult<GetCourseModel>> GetRecommendedCoursesAsync(PaginationFilter filter)
    {
        var user = await dbContext.Users
            .AsNoTracking()
            .Include(u => u.Preferences)
            .ThenInclude(p => p!.Courses)
            .FirstOrDefaultAsync(u => u.Id == currentUserContext.UserId);

        var prefs = user?.Preferences?.Courses;

        var courses = await dbContext.Courses
            .AsNoTracking()
            .Include(c => c.Product)
            .Include(c => c.CourseTags)
            .ToListAsync();

        var orderedCourses = courses
            .Select(c => (Course: c, Score: CourseRecommendationScoring.ComputeMatchScore(prefs, c.CourseTags)))
            .OrderByDescending(x => x.Score)
            .ThenBy(x => x.Course.Id)
            .Select(x => x.Course);

        var pagedCourses = orderedCourses.ToPagedResult(filter);
        var courseModels = courseMapper.ToGetCourseModels(pagedCourses.Items).ToList();

        var prereqByCourseId = await LoadPrerequisitesAsync(currentUserContext.UserId, pagedCourses.Items.Select(c => c.Id).ToList());
        foreach (var model in courseModels)
            model.Prerequisites = prereqByCourseId.GetValueOrDefault(model.Id) ?? [];

        return new PagedResult<GetCourseModel>(
            courseModels,
            pagedCourses.TotalItems,
            pagedCourses.Page,
            pagedCourses.PageSize);
    }

    public async Task<Course?> GetCourseByIdAsync(int courseId)
    {
        return await dbContext.Courses
            .Include(c => c.Product)
            .Include(c => c.CourseTags)
            .FirstOrDefaultAsync(c => c.Id == courseId);
    }

    public async Task<CourseChapterModel> GetCourseChapterAsync(int courseId, int chapterId)
    {
        var chapter = await dbContext.Chapters
            .AsNoTracking()
            .Include(c => c.Sections)
            .ThenInclude(s => s.Lessons)
            .FirstOrDefaultAsync(c => c.Id == chapterId && c.CourseId == courseId)
            ?? throw new NotFoundException(ErrorCodes.ChapterNotFound);

        var userId = currentUserContext.UserId;
        var pathIdsForCourse = dbContext.StudyPathCourses
            .AsNoTracking()
            .Where(spc => spc.CourseId == courseId)
            .Select(spc => spc.StudyPathId);

        var isEnrolled = await dbContext.UserProducts
            .AsNoTracking()
            .AnyAsync(up => up.UserId == userId && (
                up.CourseId == courseId
                || (up.StudyPathId.HasValue && pathIdsForCourse.Contains(up.StudyPathId.Value))));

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
        var course = await dbContext.Courses
            .Include(c => c.CourseTags)
            .Include(c => c.Prerequisites)
            .Include(c => c.Product)
            .FirstOrDefaultAsync(c => c.Id == courseId)
            ?? throw new NotFoundException(ErrorCodes.CourseNotFound);

        if (course.Product is null)
        {
            course.Product = new Product { Type = ProductType.Course };
        }

        course.Product.Name = model.Name;
        course.Product.Description = model.Description;
        course.Product.ThumbnailUrl = model.ThumbnailUrl;
        course.Product.Category = model.Category;
        course.Product.LogoId = model.LogoId;
        course.Product.ShortDescription = model.ShortDescription;
        course.Product.Premium = model.Premium;

        if (model.Tags is not null)
        {
            course.CourseTags.Clear();
            foreach (var t in model.Tags)
                course.CourseTags.Add(new CourseTag { Dimension = t.Dimension, Value = t.Value });
        }

        course.Prerequisites.Clear();
        if (model.PrerequisiteCourseIds is { Count: > 0 })
        {
            foreach (var prereqId in model.PrerequisiteCourseIds.Distinct())
                course.Prerequisites.Add(new CoursePrerequisite { CourseId = courseId, PrerequisiteCourseId = prereqId });
        }

        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteCourseAsync(int courseId)
    {
        var course = await dbContext.Courses.FirstOrDefaultAsync(c => c.Id == courseId);

        if (course is null)
        {
            return;
        }

        if (await dbContext.Chapters.AnyAsync(ch => ch.CourseId == courseId)
            || await dbContext.UserProducts.AnyAsync(up => up.CourseId == courseId)
            || await dbContext.StudyPathCourses.AnyAsync(spc => spc.CourseId == courseId))
        {
            throw new HandledException(ErrorCodes.CourseDeleteHasDependencies);
        }

        dbContext.Courses.Remove(course);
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
