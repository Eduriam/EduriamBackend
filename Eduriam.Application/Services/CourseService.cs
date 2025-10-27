using AutoMapper;
using Eduriam.Application.Models.Courses;
using Eduriam.Application.Services.Contracts;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Filters;
using Eduriam.Data.Repositories.Contracts;

namespace Eduriam.Application.Services;

public class CourseService(ICourseRepository courseRepository, ILessonRepository lessonRepository,
    AppDbContenxt dbContext, IMapper mapper) : ICourseService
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

    public async Task<IEnumerable<GetCourseModel>> GetUserCoursesAsync()
    {
        var res = await courseRepository.GetOwnAsync();
        return mapper.Map<List<GetCourseModel>>(res);
    }

    public async Task AddUserWithTopicsAsync(AddCourseModel courseModel, int courseId)
    {
        await InitAllInCourseAsync(courseId);
        await dbContext.SaveChangesAsync();
        
        if (courseModel.StartingLevel == null) 
            return;

        var lesson = await lessonRepository.GetFirstInCourseByLevelAsync(courseId, courseModel.StartingLevel.Value);
        if (lesson == null) 
            return;

        var userCourse = await courseRepository.GetUserCourseAsync(courseId);
        userCourse.SelectedLesson = lesson;
        await dbContext.SaveChangesAsync();
    }

    private async Task InitAllInCourseAsync(int courseId)
    {
        await courseRepository.InitLessonsInCourseAsync(courseId);
        await courseRepository.InitLessonItemsInCourseAsync(courseId);
    }

    public async Task SelectCourseAsync(int courseId)
    {
        await courseRepository.SelectCourseAsync(courseId);
        await dbContext.SaveChangesAsync();
    }
}
