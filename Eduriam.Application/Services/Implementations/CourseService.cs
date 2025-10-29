using AutoMapper;
using Eduriam.Application.Models.Courses;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Filters;
using Eduriam.Data.Repositories.Contracts;

namespace Eduriam.Application.Services.Implementations;

public class CourseService(ICourseRepository courseRepository, AppDbContenxt dbContext, IMapper mapper) : ICourseService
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
}
