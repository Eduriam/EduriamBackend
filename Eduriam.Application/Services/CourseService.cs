using AutoMapper;
using Eduriam.Application.Models.Courses;
using Eduriam.Application.Models.Topics;
using Eduriam.Application.Services.Contracts;
using Eduriam.Data.Entities;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Filters;
using Eduriam.Data.Unit;

namespace Eduriam.Application.Services;

public class CourseService : ICourseService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CourseService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public void CreateCourse(Course createCourse)
    {
        _unitOfWork.CourseRepository.Add(createCourse);
        _unitOfWork.SaveChanges();
    }

    public async Task CreateTopic(long courseId, CreateTopicModel createTopicModel)
    {
        var topic = _mapper.Map<Topic>(createTopicModel);
        _unitOfWork.TopicRepository.Add(topic);
        await _unitOfWork.CourseRepository.AddTopic(courseId, topic);
        // add record to the M:N join table
        var users = await _unitOfWork.CourseRepository.GetUsersWithTopics(courseId);
        foreach (var user in users)
        {
            user.Topics.Add(topic);
        }
        _unitOfWork.SaveChanges();

    }

    public async Task<IEnumerable<GetCourseModel>> GetCourses(CourseFilter filter)
    {
        var res = await _unitOfWork.CourseRepository.FindByFilter(filter);
        return _mapper.Map<List<GetCourseModel>>(res);
    }

    public async Task<IEnumerable<GetCourseModel>> GetUserCourses()
    {
        var res = await _unitOfWork.CourseRepository.GetOwn();
        return _mapper.Map<List<GetCourseModel>>(res);
    }

    public async Task<CourseWithFeaturedModel> GetWithFeaturedTopics(long courseId)
    {
        var course = await _unitOfWork.CourseRepository.GetWithFeaturedTopics(courseId);
        if (course != null)
        {
            return _mapper.Map<CourseWithFeaturedModel>(course);
        }
        else throw new InvalidIDException("Course does not exist.");
    }

    public async Task AddUserWithTopics(AddCourseModel courseModel, long courseId)
    {
        var course = await _unitOfWork.CourseRepository.AddUser(courseId);
        await InitAllInCourse(courseId);
        _unitOfWork.SaveChanges();
        if (courseModel.StartingLevel != null)
        {
            var lesson = await _unitOfWork.LessonRepository.GetFirstInCourseByLevel(courseId, courseModel.StartingLevel.Value);
            if (lesson != null)
            {

                var userCourse = await _unitOfWork.CourseRepository.GetUserCourse(courseId);
                userCourse.SelectedLesson = lesson;
                _unitOfWork.SaveChanges();


            }
            else throw new MyBadException("No lesson with your desired level was found in this course.");
        }


        var defaultTopics = await _unitOfWork.CourseRepository.GetDefaultTopics(courseId);
        foreach (var topic in defaultTopics)
        {
            await EnableTopic(topic.Id);
        }
        foreach (var topicId in courseModel.SelectedTopicIds)
        {
            var topic = await _unitOfWork.TopicRepository.GetWithCourse(topicId);
            if (topic != null && topic.CourseId == course.Id)
                await EnableTopic(topic.Id);
            else throw new InvalidIDException("Topic " + topicId + " does not exist in this course.");
        }
        _unitOfWork.SaveChanges();
    }

    public async Task<IEnumerable<TopicRespModel>> GetTopics(long courseId, TopicFilter filter)
    {
        var courseTopics = await _unitOfWork.CourseRepository.GetTopics(courseId, filter);
        List<TopicRespModel> resp = new();
        foreach (var topic in courseTopics)
        {
            var tmp = _mapper.Map<TopicRespModel>(topic);
            if (await _unitOfWork.TopicRepository.IsEnabled(topic.Id))
                tmp.Enabled = true;
            resp.Add(tmp);
        }
        return resp;
    }

    public async Task EnableTopicInCourse(long courseId, long topicId)
    {
        var topic = await _unitOfWork.TopicRepository.GetById(topicId);
        if (topic != null)
        {
            if (topic.CourseId == courseId)
            {
                if (await _unitOfWork.CourseRepository.IsEnrolled(courseId))
                {
                    await EnableTopic(topicId);
                    _unitOfWork.SaveChanges();
                }
                else throw new UserNotInCourseException();
            }
            else throw new InvalidIDException("There is no such topic in this course.");
        }
        else throw new InvalidIDException("Topic " + topicId + " does not exist.");
    }

    public async Task DisableTopicInCourse(long courseId, long topicId)
    {
        var topic = await _unitOfWork.TopicRepository.GetById(topicId);
        if (topic != null)
        {
            if (topic.CourseId == courseId)
            {
                if (await _unitOfWork.CourseRepository.IsEnrolled(courseId))
                {
                    await DisableTopic(topicId);
                    _unitOfWork.SaveChanges();
                }
                else throw new UserNotInCourseException();
            }
            else throw new InvalidIDException("There is no such topic in this course.");
        }
        else throw new InvalidIDException("Topic does not exist.");
    }

    private async Task EnableTopic(long topicId)
    {
        var userTopic = await _unitOfWork.TopicRepository.GetUserTopic(topicId);
        userTopic.IsEnabled = true;
        userTopic.LessonsActive = userTopic.Topic.LessonsTotal;

        var userLessons = await _unitOfWork.TopicRepository.GetUserLessons(topicId);
        foreach (var userLesson in userLessons)
        {
            userLesson.IsVisible = true;
        }
    }

    private async Task DisableTopic(long topicId)
    {
        var userTopic = await _unitOfWork.TopicRepository.GetUserTopic(topicId);
        userTopic.IsEnabled = false;

        var userLessons = await _unitOfWork.TopicRepository.GetUserLessons(topicId);
        foreach (var userLesson in userLessons)
        {
            var userTopics = await _unitOfWork.LessonRepository.GetUserTopics(userLesson.Lesson.Id);
            var hide = true;
            foreach (var ut in userTopics)
            {
                if (ut.IsEnabled)
                {
                    hide = false;
                    break;
                }
            }
            if (hide)
                userLesson.IsVisible = false;
        }
    }

    private async Task InitAllInCourse(long courseId)
    {
        var topics = await _unitOfWork.CourseRepository.GetTopics(courseId);
        foreach (var topic in topics)
        {

            await _unitOfWork.TopicRepository.AddToSelf(topic.Id);

        }
        var lessons = await _unitOfWork.CourseRepository.GetBuiltinLessons(courseId);
        foreach (var lesson in lessons)
        {

            await _unitOfWork.LessonRepository.AddToSelf(lesson.Id);

        }

    }

    public async Task SelectCourse(long courseId)
    {
        if (await _unitOfWork.CourseRepository.IsEnrolled(courseId))
        {
            await _unitOfWork.CourseRepository.SelectCourse(courseId);
            _unitOfWork.SaveChanges();
        }
        else throw new UserNotInCourseException();

    }
}
