using AutoMapper;
using Eduriam.Application.Models.Courses;
using Eduriam.Application.Models.Topics;
using Eduriam.Application.Services.Contracts;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Filters;
using Eduriam.Data.Repositories.Contracts;

namespace Eduriam.Application.Services;

public class CourseService(ICourseRepository courseRepository, ITopicRepository topicRepository, ILessonRepository lessonRepository,
    AppDbContenxt dbContext, IMapper mapper) : ICourseService
{
    public async Task CreateCourseAsync(Course createCourse)
    {
        courseRepository.Add(createCourse);
        await dbContext.SaveChangesAsync();
    }

    public async Task CreateTopicAsync(int courseId, CreateTopicModel createTopicModel)
    {
        var topic = mapper.Map<Topic>(createTopicModel);
        topicRepository.Add(topic);
        await courseRepository.AddTopicAsync(courseId, topic);
        
        var users = await courseRepository.GetUsersWithTopicsAsync(courseId);
        foreach (var user in users)
        {
            user.Topics.Add(topic);
        }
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

    public async Task<CourseWithFeaturedModel> GetWithFeaturedTopicsAsync(int courseId)
    {
        var course = await courseRepository.GetWithFeaturedTopicsAsync(courseId);
        return course != null 
            ? mapper.Map<CourseWithFeaturedModel>(course)
            : throw new InvalidIdException("Course does not exist.");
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
        await courseRepository.InitTopicsInCourseAsync(courseId);
    }

    public async Task<IEnumerable<TopicRespModel>> GetTopicsAsync(int courseId, TopicFilter filter)
    {
        if (!await courseRepository.IsEnrolledAsync(courseId))
            throw new UserNotInCourseException();

        var courseTopics = await topicRepository.GetTopicsFromCourseAsync(courseId);
        return mapper.Map<List<TopicRespModel>>(courseTopics);
    }

    public async Task EnableTopicInCourseAsync(int courseId, int topicId)
    {
        if (!await courseRepository.IsEnrolledAsync(courseId))
            throw new UserNotInCourseException();

        var topic = await topicRepository.GetByIdAsync(topicId)
            ?? throw new InvalidIdException("Topic does not exist.");

        if (!await topicRepository.IsInCourseAsync(topicId, courseId))
            throw new InvalidIdException("No such topic in this course.");

        await topicRepository.EnableOwnAsync(topicId);
        await dbContext.SaveChangesAsync();
    }

    public async Task DisableTopicInCourseAsync(int courseId, int topicId)
    {
        if (!await courseRepository.IsEnrolledAsync(courseId))
            throw new UserNotInCourseException();

        var topic = await topicRepository.GetByIdAsync(topicId)
            ?? throw new InvalidIdException("Topic does not exist.");

        if (!await topicRepository.IsInCourseAsync(topicId, courseId))
            throw new InvalidIdException("No such topic in this course.");

        await topicRepository.DisableOwnAsync(topicId);
        await dbContext.SaveChangesAsync();
    }

    public async Task SelectCourseAsync(int courseId)
    {
        await courseRepository.SelectCourseAsync(courseId);
        await dbContext.SaveChangesAsync();
    }
}
