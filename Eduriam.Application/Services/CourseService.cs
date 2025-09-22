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
    public async Task CreateCourse(Course createCourse)
    {
        courseRepository.Add(createCourse);
        await dbContext.SaveChangesAsync();
    }

    public async Task CreateTopic(int courseId, CreateTopicModel createTopicModel)
    {
        var topic = mapper.Map<Topic>(createTopicModel);
        topicRepository.Add(topic);
        await courseRepository.AddTopic(courseId, topic);
        
        var users = await courseRepository.GetUsersWithTopics(courseId);
        foreach (var user in users)
        {
            user.Topics.Add(topic);
        }
        await dbContext.SaveChangesAsync();
    }

    public async Task<IEnumerable<GetCourseModel>> GetCourses(CourseFilter filter)
    {
        var res = await courseRepository.FindByFilter(filter);
        return mapper.Map<List<GetCourseModel>>(res);
    }

    public async Task<IEnumerable<GetCourseModel>> GetUserCourses()
    {
        var res = await courseRepository.GetOwn();
        return mapper.Map<List<GetCourseModel>>(res);
    }

    public async Task<CourseWithFeaturedModel> GetWithFeaturedTopics(int courseId)
    {
        var course = await courseRepository.GetWithFeaturedTopics(courseId);
        return course != null 
            ? mapper.Map<CourseWithFeaturedModel>(course)
            : throw new InvalidIdException("Course does not exist.");
    }

    public async Task AddUserWithTopics(AddCourseModel courseModel, int courseId)
    {
        await InitAllInCourse(courseId);
        await dbContext.SaveChangesAsync();
        
        if (courseModel.StartingLevel == null) 
            return;

        var lesson = await lessonRepository.GetFirstInCourseByLevel(courseId, courseModel.StartingLevel.Value);
        if (lesson == null) 
            return;

        var userCourse = await courseRepository.GetUserCourse(courseId);
        userCourse.SelectedLesson = lesson;
        await dbContext.SaveChangesAsync();
    }

    private async Task InitAllInCourse(int courseId)
    {
        await courseRepository.InitLessonsInCourse(courseId);
        await courseRepository.InitLessonItemsInCourse(courseId);
        await courseRepository.InitTopicsInCourse(courseId);
    }

    public async Task<IEnumerable<TopicRespModel>> GetTopics(int courseId, TopicFilter filter)
    {
        if (!await courseRepository.IsEnrolled(courseId))
            throw new UserNotInCourseException();

        var courseTopics = await topicRepository.GetTopicsFromCourse(courseId);
        return mapper.Map<List<TopicRespModel>>(courseTopics);
    }

    public async Task EnableTopicInCourse(int courseId, int topicId)
    {
        if (!await courseRepository.IsEnrolled(courseId))
            throw new UserNotInCourseException();

        var topic = await topicRepository.GetById(topicId)
            ?? throw new InvalidIdException("Topic does not exist.");

        if (!await topicRepository.IsInCourse(topicId, courseId))
            throw new InvalidIdException("No such topic in this course.");

        await topicRepository.EnableOwn(topicId);
        await dbContext.SaveChangesAsync();
    }

    public async Task DisableTopicInCourse(int courseId, int topicId)
    {
        if (!await courseRepository.IsEnrolled(courseId))
            throw new UserNotInCourseException();

        var topic = await topicRepository.GetById(topicId)
            ?? throw new InvalidIdException("Topic does not exist.");

        if (!await topicRepository.IsInCourse(topicId, courseId))
            throw new InvalidIdException("No such topic in this course.");

        await topicRepository.DisableOwn(topicId);
        await dbContext.SaveChangesAsync();
    }

    public async Task SelectCourse(int courseId)
    {
        await courseRepository.SelectCourse(courseId);
        await dbContext.SaveChangesAsync();
    }
}
