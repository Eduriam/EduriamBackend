using Eduriam.Application.Mappers;
using Eduriam.Application.Models.Courses;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Application.Exceptions;
using Eduriam.Data.Extensions;
using Eduriam.Data.Filters;
using Eduriam.Data.Results;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class CourseService(AppDbContext dbContext, CourseMapper courseMapper) : ICourseService
{
    public async Task<int> CreateCourseAsync(CourseCreateModel model)
    {
        var course = new Course
        {
            Name = model.Name,
            Description = model.Description,
            ThumbnailUrl = model.ThumbnailUrl
        };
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

    public async Task<Course?> GetCourseByIdAsync(int courseId)
    {
        return await dbContext.Courses.FirstOrDefaultAsync(c => c.Id == courseId);
    }

    public async Task UpdateCourseAsync(int courseId, CourseUpdateModel model)
    {
        var course = await dbContext.Courses.FirstOrDefaultAsync(c => c.Id == courseId)
            ?? throw new NotFoundException("Course does not exist.");

        course.Name = model.Name;
        course.Description = model.Description;
        course.ThumbnailUrl = model.ThumbnailUrl;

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
            || await dbContext.UserCourses.AnyAsync(uc => uc.CourseId == courseId))
        {
            throw new HandledException("Course cannot be deleted because dependent records exist.");
        }

        dbContext.Courses.Remove(course);
        await dbContext.SaveChangesAsync();
    }
}
