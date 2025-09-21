using AutoMapper;
using Eduriam.Application.Config;
using Eduriam.Application.Models.Lessons;
using Eduriam.Application.Services.Contracts;
using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Enums;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Filters;
using Eduriam.Data.Unit;
using Microsoft.Extensions.Options;

namespace Eduriam.Application.Services;

public class LessonService : ILessonService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly LearningSettings _configuration;

    public LessonService(IUnitOfWork unitOfWork, IMapper mapper, IOptions<LearningSettings> configuration)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _configuration = configuration.Value;
    }

    public async Task<CreateLessonRespModel> CreateBuiltinLesson(CreateBuiltinLessonModel builtinLessonModel, long courseId)
    {
        var course = await _unitOfWork.CourseRepository.GetById(courseId);
        if (course != null)
        {
            var lesson = _mapper.Map<Lesson>(builtinLessonModel);
            lesson.IsCustom = false;
            _unitOfWork.LessonRepository.Add(lesson);
            lesson.Course = course;
            _unitOfWork.SaveChanges();

            foreach (var itemModel in builtinLessonModel.Items)
            {
                var item = await _unitOfWork.LessonItemRepository.GetById(itemModel.Id);
                if (item != null)
                {
                    if (item.Type == lesson.Type)
                        await _unitOfWork.LessonRepository.AddLessonItemWithOrder(lesson.Id, item, itemModel.OrderInLesson);
                    else throw new LessonTypeMismatchException();
                }
                    
                else throw new InvalidIDException("Item " + itemModel.Id + " does not exist.");
            }

            // add record to the M:N join table
            var users = await _unitOfWork.CourseRepository.GetUsers(courseId);
            foreach (var user in users)
            {
                await _unitOfWork.LessonRepository.AddToUser(lesson.Id, user);
            }
            _unitOfWork.SaveChanges();
            return _mapper.Map<CreateLessonRespModel>(lesson);
        }
        else throw new InvalidIDException("Course does not exist.");
    }

    public async Task<CreateLessonRespModel> CreateCustomLesson(CreateCustomLessonModel customLessonModel, long courseId)
    {
        var course = await _unitOfWork.CourseRepository.GetById(courseId);
        if (course != null)
        {
            if (await _unitOfWork.CourseRepository.IsEnrolled(courseId))
            {
                var lesson = _mapper.Map<Lesson>(customLessonModel);
                lesson.IsCustom = true;
                lesson.Type = LessonType.VOCABULARY;
                _unitOfWork.LessonRepository.Add(lesson);
                lesson.Course = course;
                _unitOfWork.LessonRepository.AddAuthor(lesson);
                _unitOfWork.SaveChanges();
                var userLesson = await _unitOfWork.LessonRepository.GetUserLesson(lesson.Id);
                foreach (var itemModel in customLessonModel.Items)
                {
                    var word = await _unitOfWork.LessonItemRepository.GetWordById(itemModel.Id);
                    if (word != null)
                    {
                        if (await _unitOfWork.LessonRepository.AddLessonItem(lesson.Id, word))
                        {
                            var userItem = await _unitOfWork.LessonItemRepository.GetUserLessonItem(word.Id);
                            if (userItem != null && userItem.ItemState == LessonItemState.REVIEW)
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
                await _unitOfWork.LessonRepository.AddToSelf(lesson.Id);

                _unitOfWork.SaveChanges();
                return _mapper.Map<CreateLessonRespModel>(lesson);
            }
            else throw new UserNotInCourseException();
        }
        else throw new InvalidIDException("Course does not exist.");
    }

    public async Task AddLessonToTopic(long topicId, long lessonId)
    {
        var topic = await _unitOfWork.TopicRepository.GetById(topicId);
        if (topic != null)
        {
            await _unitOfWork.LessonRepository.AddTopic(lessonId, topic);
            var userTopics = await _unitOfWork.TopicRepository.GetUserTopics(topic.Id);
            foreach (var userTopic in userTopics)
            {
                if (userTopic.IsEnabled)
                {
                    await _unitOfWork.LessonRepository.EnableLesson(userTopic.UserId, lessonId);
                }
                if (_unitOfWork.LessonRepository.IsVisible(userTopic.UserId, lessonId))
                    userTopic.LessonsActive++;

            }
            topic.LessonsTotal++;
            _unitOfWork.SaveChanges();
        }
        else throw new InvalidIDException("Topic does not exist.");
    }

    public async Task RemoveLessonFromTopic(long topicId, long lessonId)
    {
        var topic = await _unitOfWork.TopicRepository.GetById(topicId);
        if (topic != null)
        {
            await _unitOfWork.LessonRepository.RemoveTopic(lessonId, topic);
            _unitOfWork.SaveChanges();
        }
        else throw new InvalidIDException("Topic does not exist.");
    }

    public async Task<IEnumerable<GetLessonBriefModel>> GetLessonsInCourse(long courseId, LessonFilter filter)
    {
        if (await _unitOfWork.CourseRepository.IsEnrolled(courseId))
        {
            var courseLessons = await _unitOfWork.LessonRepository.GetLessonsFromCourse(courseId, filter);
            return _mapper.Map<List<GetLessonBriefModel>>(courseLessons);
        }
        throw new UserNotInCourseException();
    }

    public async Task EnableLesson(long lessonId)

    {
        if (await _unitOfWork.LessonRepository.EnableOwn(lessonId))
        {
            var userTopics = await _unitOfWork.LessonRepository.GetUserTopics(lessonId);
            foreach (var ut in userTopics)
            {
                ut.LessonsActive++;
                if (ut.LessonsActive == ut.Topic.LessonsTotal)
                    ut.IsEnabled = true;
            }
        }
        _unitOfWork.SaveChanges();
    }

    public async Task DisableLesson(long lessonId)
    {
        if (await _unitOfWork.LessonRepository.DisableOwn(lessonId))
        {
            var userTopics = await _unitOfWork.LessonRepository.GetUserTopics(lessonId);
            foreach (var ut in userTopics)
            {
                ut.LessonsActive--;
                if (ut.LessonsActive == 0)
                    ut.IsEnabled = false;
            }
        }
        _unitOfWork.SaveChanges();
    }

    public async Task ChangeFeedback(long courseId, long lessonId, LessonFeedbackModel feedbackModel)
    {
        if (await _unitOfWork.CourseRepository.IsEnrolled(courseId))
        {
            var lesson = await _unitOfWork.LessonRepository.GetById(lessonId);
            if (lesson != null)
            {
                if (lesson.CourseId == courseId)
                {
                    var feedback = await _unitOfWork.LessonRepository.GetFeedback(lessonId);
                    if (feedback == null)
                    {
                        var newFeedback = new LessonFeedback();
                        if (feedbackModel.State != null)
                        {
                            newFeedback.State = feedbackModel.State;
                        }
                        if (feedbackModel.Text != null)
                        {
                            newFeedback.Text = feedbackModel.Text;
                        }
                        await _unitOfWork.LessonRepository.AddFeedback(lessonId, newFeedback);
                    }
                    else
                    {
                        if (feedbackModel.State != null)
                        {
                            feedback.State = feedbackModel.State;
                        }
                        if (feedbackModel.Text != null)
                        {
                            feedback.Text = feedbackModel.Text;
                        }
                    }
                    
                    _unitOfWork.SaveChanges();
                }
                else throw new InvalidIDException("No such lesson in this course.");
            }
            else throw new InvalidIDException("Lesson does not exist.");
        }
        else throw new UserNotInCourseException();
    }

    public async Task ModifyLessonStatus(long courseId, long lessonId, LessonStatusModel lessonStatusModel)
    {
        var lesson = await _unitOfWork.LessonRepository.GetWithItems(lessonId);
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
                await _unitOfWork.LessonRepository.SetFavorite(lessonId, (bool)lessonStatusModel.Favorite);
            }
            if (lessonStatusModel.MarkAsLearned == true)
            {
                foreach (var item in lesson.LessonItems)
                {
                    var userLessonItem = await _unitOfWork.LessonItemRepository.GetUserLessonItem(item.Id);

                    userLessonItem.Easiness = _configuration.BoostEasiness;
                    userLessonItem.Interval = _configuration.BoostInterval;
                    userLessonItem.Repetitions = _configuration.BoostRepetitions;
                    userLessonItem.DateToReview = DateTime.Today.AddDays(userLessonItem.Interval);
                    userLessonItem.ItemState = LessonItemState.REVIEW;
                }
                var userLesson = await _unitOfWork.LessonRepository.GetUserLesson(lessonId);
                userLesson.ItemsDone = lesson.ItemsTotal;
                userLesson.IsLearned = true;
            }
            _unitOfWork.SaveChanges();
        }
        else throw new InvalidIDException("No such lesson in this course.");

    }


    public async Task ModifyCustomLesson(long courseId, long lessonId, ModifyLessonModel modifyLessonModel)
    {
        if (await _unitOfWork.CourseRepository.IsEnrolled(courseId))
        {
            var lesson = await _unitOfWork.LessonRepository.GetForUser(lessonId);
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

                    _unitOfWork.SaveChanges();
                }
                else throw new InvalidIDException("No such lesson in this course.");
            }
            else throw new AccessDeniedException("You have not created this lesson.");
        }
        else throw new UserNotInCourseException();
    }

    public async Task DeleteCustomLesson(long courseId, long lessonId)
    {
        var lesson = await _unitOfWork.LessonRepository.GetById(lessonId);
        if (lesson != null && lesson.CourseId == courseId)
        {
            await _unitOfWork.LessonRepository.DeleteCustom(lessonId);
            _unitOfWork.SaveChanges();
        }
        else throw new InvalidIDException("No such lesson in this course.");
    }

    public async Task<GetLessonModel> GetLesson(long courseId, long lessonId)
    {
        if (await _unitOfWork.CourseRepository.IsEnrolled(courseId))
        {
            var lesson = await _unitOfWork.LessonRepository.GetForUser(lessonId);
            if (lesson != null)
            {
                if (lesson.CourseId == courseId)
                {
                    var lessonModel = _mapper.Map<GetLessonModel>(lesson);
                    if (_unitOfWork.LessonRepository.IsVisibleToSelf(lessonId))
                        lessonModel.Visible = true;

                    if (_unitOfWork.LessonRepository.IsFavorite(lessonId))
                        lessonModel.Favorite = true;

                    var feedback = await _unitOfWork.LessonRepository.GetFeedback(lessonId);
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
