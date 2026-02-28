using AutoMapper;
using Eduriam.Application.Models.Courses;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Filters;
using Eduriam.Data.Identity;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class CourseService(AppDbContext dbContext, ICurrentUserContext userContext, IMapper mapper) : ICourseService
{
    public async Task<int> CreateCourseAsync(CreateCourseModel model)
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

    public async Task<IEnumerable<GetCourseModel>> GetCoursesAsync(CourseFilter filter)
    {
        var res = await dbContext.Courses.ToListAsync();
        return mapper.Map<List<GetCourseModel>>(res);
    }

    public async Task<Course?> GetCourseByIdAsync(int courseId)
    {
        return await dbContext.Courses.FirstOrDefaultAsync(c => c.Id == courseId);
    }

    public async Task UpdateCourseAsync(int courseId, UpdateCourseModel model)
    {
        var course = await dbContext.Courses.FirstOrDefaultAsync(c => c.Id == courseId)
            ?? throw new InvalidIdException("Course does not exist.");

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

        dbContext.Courses.Remove(course);
        await dbContext.SaveChangesAsync();
    }
}
