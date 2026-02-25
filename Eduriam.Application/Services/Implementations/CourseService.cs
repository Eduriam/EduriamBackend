using AutoMapper;
using Eduriam.Application.Models.Courses;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Filters;
using Eduriam.Data.Repositories.Contracts;

namespace Eduriam.Application.Services.Implementations;

public class CourseService(ICourseRepository courseRepository, AppDbContext dbContext, IMapper mapper) : ICourseService
{
    public async Task CreateCourseAsync(Course createCourse)
    {
        courseRepository.Add(createCourse);
        await dbContext.SaveChangesAsync();
    }

    public async Task<IEnumerable<GetCourseModel>> GetCoursesAsync(CourseFilter filter)
    {
        var res = await courseRepository.FindByFilterAsync(filter);
        return mapper.Map<List<GetCourseModel>>(res);
    }

    public async Task SelectCourseAsync(int courseId)
    {
        await courseRepository.SelectCourseAsync(courseId);
        await dbContext.SaveChangesAsync();
    }

    public async Task<Course> GetCourseByIdAsync(int courseId)
    {
        return await courseRepository.GetByIdAsync(courseId)
            ?? throw new InvalidIdException("Course does not exist.");
    }

    public async Task UpdateCourseAsync(int courseId, Course updateModel)
    {
        var course = await courseRepository.GetByIdAsync(courseId)
            ?? throw new InvalidIdException("Course does not exist.");

        course.Name = updateModel.Name;
        course.Description = updateModel.Description;
        course.ThumbnailUrl = updateModel.ThumbnailUrl;

        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteCourseAsync(int courseId)
    {
        var course = await courseRepository.GetByIdAsync(courseId)
            ?? throw new InvalidIdException("Course does not exist.");

        courseRepository.Remove(course);
        await dbContext.SaveChangesAsync();
    }
}
