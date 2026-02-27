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
    public async Task CreateCourseAsync(Course createCourse)
    {
        dbContext.Courses.Add(createCourse);
        await dbContext.SaveChangesAsync();
    }

    public async Task<IEnumerable<GetCourseModel>> GetCoursesAsync(CourseFilter filter)
    {
        var res = await dbContext.Courses.ToListAsync();
        return mapper.Map<List<GetCourseModel>>(res);
    }

    public async Task SelectCourseAsync(int courseId)
    {
        var course = await dbContext.Courses.FirstOrDefaultAsync(c => c.Id == courseId)
            ?? throw new InvalidIdException("Course does not exist.");

        var user = await dbContext.Users.Include(u => u.SelectedCourse)
            .FirstAsync(u => u.Id == userContext.UserId);

        user.SelectedCourse = course;
        await dbContext.SaveChangesAsync();
    }

    public async Task<Course> GetCourseByIdAsync(int courseId)
    {
        return await dbContext.Courses.FirstOrDefaultAsync(c => c.Id == courseId)
            ?? throw new InvalidIdException("Course does not exist.");
    }

    public async Task UpdateCourseAsync(int courseId, Course updateModel)
    {
        var course = await dbContext.Courses.FirstOrDefaultAsync(c => c.Id == courseId)
            ?? throw new InvalidIdException("Course does not exist.");

        course.Name = updateModel.Name;
        course.Description = updateModel.Description;
        course.ThumbnailUrl = updateModel.ThumbnailUrl;

        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteCourseAsync(int courseId)
    {
        var course = await dbContext.Courses.FirstOrDefaultAsync(c => c.Id == courseId)
            ?? throw new InvalidIdException("Course does not exist.");

        dbContext.Courses.Remove(course);
        await dbContext.SaveChangesAsync();
    }
}
