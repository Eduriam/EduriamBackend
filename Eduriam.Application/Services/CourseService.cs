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

public class CourseService : ICourseService
{
    private readonly ICourseRepository _courseRepository;
    private readonly ITopicRepository _topicRepository;
    private readonly ILessonRepository _lessonRepository;
    private readonly AppDbContenxt _dbContext;
    private readonly IMapper _mapper;

    public CourseService(ICourseRepository courseRepository, ITopicRepository topicRepository, ILessonRepository lessonRepository, AppDbContenxt dbContext, IMapper mapper)
    {
        _courseRepository = courseRepository;
        _topicRepository = topicRepository;
        _lessonRepository = lessonRepository;
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public void CreateCourse(Course createCourse)
    {
        _courseRepository.Add(createCourse);
        _dbContext.SaveChanges();
    }

    public async Task CreateTopic(int courseId, CreateTopicModel createTopicModel)
    {
        var topic = _mapper.Map<Topic>(createTopicModel);
        _topicRepository.Add(topic);
        await _courseRepository.AddTopic(courseId, topic);
        // add record to the M:N join table
        var users = await _courseRepository.GetUsersWithTopics(courseId);
        foreach (var user in users)
        {
            user.Topics.Add(topic);
        }
        _dbContext.SaveChanges();
    }

    public async Task<IEnumerable<GetCourseModel>> GetCourses(CourseFilter filter)
    {
        var res = await _courseRepository.FindByFilter(filter);
        return _mapper.Map<List<GetCourseModel>>(res);
    }

    public async Task<IEnumerable<GetCourseModel>> GetUserCourses()
    {
        var res = await _courseRepository.GetOwn();
        return _mapper.Map<List<GetCourseModel>>(res);
    }

    public async Task<CourseWithFeaturedModel> GetWithFeaturedTopics(int courseId)
    {
        var course = await _courseRepository.GetWithFeaturedTopics(courseId);
        if (course != null)
        {
            return _mapper.Map<CourseWithFeaturedModel>(course);
        }
        else throw new InvalidIDException("Course does not exist.");
    }

    public async Task AddUserWithTopics(AddCourseModel courseModel, int courseId)
    {
        var course = await _courseRepository.AddUser(courseId);
        await InitAllInCourse(courseId);
        _dbContext.SaveChanges();
        if (courseModel.StartingLevel != null)
        {
            var lesson = await _lessonRepository.GetFirstInCourseByLevel(courseId, courseModel.StartingLevel.Value);
            if (lesson != null)
            {
                var userCourse = await _courseRepository.GetUserCourse(courseId);
                userCourse.SelectedLesson = lesson;
                _dbContext.SaveChanges();
            }
        }
    }

    private async Task InitAllInCourse(int courseId)
    {
        await _courseRepository.InitLessonsInCourse(courseId);
        await _courseRepository.InitLessonItemsInCourse(courseId);
        await _courseRepository.InitTopicsInCourse(courseId);
    }

    public async Task<IEnumerable<TopicRespModel>> GetTopics(int courseId, TopicFilter filter)
    {
        if (await _courseRepository.IsEnrolled(courseId))
        {
            var courseTopics = await _topicRepository.GetTopicsFromCourse(courseId);
            return _mapper.Map<List<TopicRespModel>>(courseTopics);
        }
        throw new UserNotInCourseException();
    }

    public async Task EnableTopicInCourse(int courseId, int topicId)
    {
        if (await _courseRepository.IsEnrolled(courseId))
        {
            var topic = await _topicRepository.GetById(topicId);
            if (topic != null)
            {
                if (await _topicRepository.IsInCourse(topicId, courseId))
                {
                    await _topicRepository.EnableOwn(topicId);
                    _dbContext.SaveChanges();
                }
                else throw new InvalidIDException("No such topic in this course.");
            }
            else throw new InvalidIDException("Topic does not exist.");
        }
        else throw new UserNotInCourseException();
    }

    public async Task DisableTopicInCourse(int courseId, int topicId)
    {
        if (await _courseRepository.IsEnrolled(courseId))
        {
            var topic = await _topicRepository.GetById(topicId);
            if (topic != null)
            {
                if (await _topicRepository.IsInCourse(topicId, courseId))
                {
                    await _topicRepository.DisableOwn(topicId);
                    _dbContext.SaveChanges();
                }
                else throw new InvalidIDException("No such topic in this course.");
            }
            else throw new InvalidIDException("Topic does not exist.");
        }
        else throw new UserNotInCourseException();
    }

    public async Task SelectCourse(int courseId)
    {
        await _courseRepository.SelectCourse(courseId);
        _dbContext.SaveChanges();
    }
}
