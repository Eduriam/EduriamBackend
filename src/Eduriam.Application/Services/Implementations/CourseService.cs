using Eduriam.Application.Exceptions;
using Eduriam.Application.Errors;
using Eduriam.Application.Mappers;
using Eduriam.Application.Models.Courses;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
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
    public async Task<int> CreateCourseAsync(CourseCreateModel model)
    {
        var course = new Course
        {
            Name = model.Name,
            Description = model.Description,
            ThumbnailUrl = model.ThumbnailUrl
        };

        if (model.Tags is { Count: > 0 })
        {
            foreach (var t in model.Tags)
                course.CourseTags.Add(new CourseTag { Dimension = t.Dimension, Value = t.Value });
        }

        dbContext.Courses.Add(course);
        await dbContext.SaveChangesAsync();
        return course.Id;
    }

    public async Task<PagedResult<GetCourseModel>> GetCoursesAsync(PaginationFilter filter)
    {
        var query = dbContext.Courses.AsQueryable();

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
            .Include(c => c.CourseTags)
            .ToListAsync();

        var orderedCourses = courses
            .Select(c => (Course: c, Score: CourseRecommendationScoring.ComputeMatchScore(prefs, c.CourseTags)))
            .OrderByDescending(x => x.Score)
            .ThenBy(x => x.Course.Id)
            .Select(x => x.Course);

        var pagedCourses = orderedCourses.ToPagedResult(filter);
        var courseModels = courseMapper.ToGetCourseModels(pagedCourses.Items).ToList();

        return new PagedResult<GetCourseModel>(
            courseModels,
            pagedCourses.TotalItems,
            pagedCourses.Page,
            pagedCourses.PageSize);
    }

    public async Task<Course?> GetCourseByIdAsync(int courseId)
    {
        return await dbContext.Courses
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
        var isEnrolled = await dbContext.UserCourses
            .AnyAsync(uc => uc.UserId == userId && uc.CourseId == courseId);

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
            .FirstOrDefaultAsync(c => c.Id == courseId)
            ?? throw new NotFoundException(ErrorCodes.CourseNotFound);

        course.Name = model.Name;
        course.Description = model.Description;
        course.ThumbnailUrl = model.ThumbnailUrl;

        if (model.Tags is not null)
        {
            course.CourseTags.Clear();
            foreach (var t in model.Tags)
                course.CourseTags.Add(new CourseTag { Dimension = t.Dimension, Value = t.Value });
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
            || await dbContext.UserCourses.AnyAsync(uc => uc.CourseId == courseId)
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
