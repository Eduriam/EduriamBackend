using AutoMapper;
using Eduriam.Application.Models.Lessons;
using Eduriam.Application.Options;
using Eduriam.Application.Services.Contracts;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Enums;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Filters;
using Eduriam.Data.Identity;
using Eduriam.Data.Repositories.Contracts;
using Microsoft.Extensions.Options;

namespace Eduriam.Application.Services;

public class LessonService : ILessonService
{
    private readonly ILessonRepository _lessonRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly ITopicRepository _topicRepository;
    private readonly ILessonItemRepository _lessonItemRepository;
    private readonly AppDbContenxt _dbContext;
    private readonly IMapper _mapper;
    private readonly LearningOptions _configuration;
    private readonly IRoleGuard _roleGuard;

    public LessonService(ILessonRepository lessonRepository, ICourseRepository courseRepository, ITopicRepository topicRepository, ILessonItemRepository lessonItemRepository, AppDbContenxt dbContext, IMapper mapper, IOptions<LearningOptions> configuration, IRoleGuard roleGuard)
    {
        _lessonRepository = lessonRepository;
        _courseRepository = courseRepository;
        _topicRepository = topicRepository;
        _lessonItemRepository = lessonItemRepository;
        _dbContext = dbContext;
        _mapper = mapper;
        _configuration = configuration.Value;
        _roleGuard = roleGuard;
    }

    public async Task<CreateLessonRespModel> CreateBuiltinLesson(CreateBuiltinLessonModel builtinLessonModel, int courseId)
    {
        var course = await _courseRepository.GetById(courseId);
        if (course != null)
        {
            var lesson = _mapper.Map<Lesson>(builtinLessonModel);
            lesson.IsCustom = false;
            _lessonRepository.Add(lesson);
            lesson.Course = course;
            await _dbContext.SaveChangesAsync();

            foreach (var itemModel in builtinLessonModel.Items)
            {
                var item = await _lessonItemRepository.GetById(itemModel.Id);
                if (item != null)
                {
                    if (item.Type == lesson.Type)
                        await _lessonRepository.AddLessonItemWithOrder(lesson.Id, item, itemModel.OrderInLesson);
                    else throw new LessonTypeMismatchException();
                }
                    
                else throw new InvalidIDException("Item " + itemModel.Id + " does not exist.");
            }

            // add record to the M:N join table
            var users = await _courseRepository.GetUsers(courseId);
            foreach (var user in users)
            {
                await _lessonRepository.AddToUser(lesson.Id, user);
            }
            await _dbContext.SaveChangesAsync();
            return _mapper.Map<CreateLessonRespModel>(lesson);
        }
        else throw new InvalidIDException("Course does not exist.");
    }

    public async Task<CreateLessonRespModel> CreateCustomLesson(CreateCustomLessonModel customLessonModel, int courseId)
    {
        var course = await _courseRepository.GetById(courseId);
        if (course != null)
        {
            if (await _courseRepository.IsEnrolled(courseId))
            {
                var lesson = _mapper.Map<Lesson>(customLessonModel);
                lesson.IsCustom = true;
                lesson.Type = LessonType.Vocabulary;
                _lessonRepository.Add(lesson);
                lesson.Course = course;
                lesson.AuthorId = _roleGuard.user.Id;
                _dbContext.SaveChanges();
                var userLesson = await _lessonRepository.GetUserLesson(lesson.Id);
                foreach (var itemModel in customLessonModel.Items)
                {
                    var word = await _lessonItemRepository.GetWordById(itemModel.Id);
                    if (word != null)
                    {
                        if (await _lessonRepository.AddLessonItem(lesson.Id, word))
                        {
                            var userItem = await _lessonItemRepository.GetUserLessonItem(word.Id);
                            if (userItem != null && userItem.ItemState == LessonItemState.Review)
                            {
                                userLesson.ItemsDone++;

                            }
                        }
                    }
                    else throw new InvalidIDException("Word " + itemModel.Id + " does not exist.");
                }
                if (userLesson.ItemsDone >= userLesson.Lesson.ItemsTotal)
                {
                    userLesson.IsLearned = true;
                }
                else
                    userLesson.IsLearned = false;

                // add record to the M:N join table
                await _lessonRepository.AddToSelf(lesson.Id);

                await _dbContext.SaveChangesAsync();
                return _mapper.Map<CreateLessonRespModel>(lesson);
            }
            else throw new UserNotInCourseException();
        }
        else throw new InvalidIDException("Course does not exist.");
    }

    public async Task AddLessonToTopic(int topicId, int lessonId)
    {
        var topic = await _topicRepository.GetById(topicId);
        if (topic != null)
        {
            await _lessonRepository.AddTopic(lessonId, topic);
            var userTopics = await _topicRepository.GetUserTopics(topic.Id);
            foreach (var userTopic in userTopics)
            {
                if (userTopic.IsEnabled)
                {
                    await _lessonRepository.EnableLesson(userTopic.UserId, lessonId);
                }
                if (await _lessonRepository.IsVisible(userTopic.UserId, lessonId))
                    userTopic.LessonsActive++;

            }
            topic.LessonsTotal++;
            await _dbContext.SaveChangesAsync();
        }
        else throw new InvalidIDException("Topic does not exist.");
    }

    public async Task RemoveLessonFromTopic(int topicId, int lessonId)
    {
        var topic = await _topicRepository.GetById(topicId);
        if (topic != null)
        {
            await _lessonRepository.RemoveTopic(lessonId, topic);
            await _dbContext.SaveChangesAsync();
        }
        else throw new InvalidIDException("Topic does not exist.");
    }

    public async Task<IEnumerable<GetLessonBriefModel>> GetLessonsInCourse(int courseId, LessonFilter filter)
    {
        if (await _courseRepository.IsEnrolled(courseId))
        {
            var courseLessons = await _lessonRepository.GetLessonsFromCourse(courseId, filter);
            return _mapper.Map<List<GetLessonBriefModel>>(courseLessons);
        }
        throw new UserNotInCourseException();
    }

    public async Task EnableLesson(int lessonId)

    {
        if (await _lessonRepository.EnableOwn(lessonId))
        {
            var userTopics = await _lessonRepository.GetUserTopics(lessonId);
            foreach (var ut in userTopics)
            {
                ut.LessonsActive++;
                if (ut.LessonsActive == ut.Topic.LessonsTotal)
                    ut.IsEnabled = true;
            }
        }
        _dbContext.SaveChanges();
    }

    public async Task DisableLesson(int lessonId)
    {
        if (await _lessonRepository.DisableOwn(lessonId))
        {
            var userTopics = await _lessonRepository.GetUserTopics(lessonId);
            foreach (var ut in userTopics)
            {
                ut.LessonsActive--;
                if (ut.LessonsActive == 0)
                    ut.IsEnabled = false;
            }
        }
        _dbContext.SaveChanges();
    }

    public async Task ChangeFeedback(int courseId, int lessonId, LessonFeedbackModel feedbackModel)
    {
        if (await _courseRepository.IsEnrolled(courseId))
        {
            var lesson = await _lessonRepository.GetById(lessonId);
            if (lesson != null)
            {
                if (lesson.CourseId == courseId)
                {
                    var feedback = await _lessonRepository.GetFeedback(lessonId);
                    if (feedback == null)
                    {
                        var newFeedback = new LessonFeedback();
                        if (feedbackModel.State != null)
                        {
                            newFeedback.State = feedbackModel.State.Value;
                        }
                        if (feedbackModel.Text != null)
                        {
                            newFeedback.Text = feedbackModel.Text;
                        }
                        await _lessonRepository.AddFeedback(lessonId, newFeedback);
                    }
                    else
                    {
                        if (feedbackModel.State != null)
                        {
                            feedback.State = feedbackModel.State.Value;
                        }
                        if (feedbackModel.Text != null)
                        {
                            feedback.Text = feedbackModel.Text;
                        }
                    }
                    
                    _dbContext.SaveChanges();
                }
                else throw new InvalidIDException("No such lesson in this course.");
            }
            else throw new InvalidIDException("Lesson does not exist.");
        }
        else throw new UserNotInCourseException();
    }

    public async Task ModifyLessonStatus(int courseId, int lessonId, LessonStatusModel lessonStatusModel)
    {
        var lesson = await _lessonRepository.GetWithItems(lessonId);
        if (lesson != null && lesson.CourseId == courseId)
        {
            if (lessonStatusModel.Visible != null)
            {
                if (lessonStatusModel.Visible == true)
                {
                    await EnableLesson(lessonId);
                }
                else await DisableLesson(lessonId);
            }
            if (lessonStatusModel.Favorite != null)
            {
                await _lessonRepository.SetFavorite(lessonId, (bool)lessonStatusModel.Favorite);
            }
            if (lessonStatusModel.MarkAsLearned == true)
            {
                foreach (var item in lesson.LessonItems)
                {
                    var userLessonItem = await _lessonItemRepository.GetUserLessonItem(item.Id);

                    userLessonItem.Easiness = _configuration.BoostEasiness;
                    userLessonItem.Interval = _configuration.BoostInterval;
                    userLessonItem.Repetitions = _configuration.BoostRepetitions;
                    userLessonItem.DateToReview = DateTime.Today.AddDays(userLessonItem.Interval);
                    userLessonItem.ItemState = LessonItemState.Review;
                }
                var userLesson = await _lessonRepository.GetUserLesson(lessonId);
                userLesson.ItemsDone = lesson.ItemsTotal;
                userLesson.IsLearned = true;
            }
            _dbContext.SaveChanges();
        }
        else throw new InvalidIDException("No such lesson in this course.");

    }


    public async Task ModifyCustomLesson(int courseId, int lessonId, ModifyLessonModel modifyLessonModel)
    {
        if (await _courseRepository.IsEnrolled(courseId))
        {
            var lesson = await _lessonRepository.GetForUser(lessonId);
            if (lesson.IsCustom)
            {
                if (lesson.CourseId == courseId)
                {
                    if (modifyLessonModel.Name != null)
                    {
                        lesson.Name = modifyLessonModel.Name;
                    }
                    if (modifyLessonModel.Description != null)
                    {
                        lesson.Description = modifyLessonModel.Description;
                    }

                    _dbContext.SaveChanges();
                }
                else throw new InvalidIDException("No such lesson in this course.");
            }
            else throw new AccessDeniedException("You have not created this lesson.");
        }
        else throw new UserNotInCourseException();
    }

    public async Task DeleteCustomLesson(int courseId, int lessonId)
    {
        var lesson = await _lessonRepository.GetById(lessonId);
        if (lesson != null && lesson.CourseId == courseId)
        {
            await _lessonRepository.DeleteCustom(lessonId);
            await _dbContext.SaveChangesAsync();
        }
        else throw new InvalidIDException("No such lesson in this course.");
    }

    public async Task<GetLessonModel> GetLesson(int courseId, int lessonId)
    {
        if (await _courseRepository.IsEnrolled(courseId))
        {
            var lesson = await _lessonRepository.GetForUser(lessonId);
            if (lesson != null)
            {
                if (lesson.CourseId == courseId)
                {
                    var lessonModel = _mapper.Map<GetLessonModel>(lesson);
                    if (await _lessonRepository.IsVisibleToSelf(lessonId))
                        lessonModel.Visible = true;

                    if (await _lessonRepository.IsFavorite(lessonId))
                        lessonModel.Favorite = true;

                    var feedback = await _lessonRepository.GetFeedback(lessonId);
                    if (feedback != null)
                    {
                        lessonModel.Feedback = _mapper.Map<LessonFeedbackModel>(feedback);
                    }
                    return lessonModel;
                }
                else throw new InvalidIDException("No such lesson in this course.");
            }
            else throw new InvalidIDException("Lesson does not exist.");
        }
        else throw new UserNotInCourseException();
    }

}
