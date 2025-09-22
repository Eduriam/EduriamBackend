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

public class LessonService(ILessonRepository lessonRepository, ICourseRepository courseRepository, ITopicRepository topicRepository,
    ILessonItemRepository lessonItemRepository, AppDbContenxt dbContext, IMapper mapper, IOptions<LearningOptions> configuration,
    IRoleGuard roleGuard) : ILessonService
{
    private readonly LearningOptions _configuration = configuration.Value;

    public async Task<CreateLessonRespModel> CreateBuiltinLesson(CreateBuiltinLessonModel builtinLessonModel, int courseId)
    {
        var course = await courseRepository.GetById(courseId) 
            ?? throw new InvalidIdException("Course does not exist.");

        var lesson = mapper.Map<Lesson>(builtinLessonModel);
        lesson.IsCustom = false;
        lessonRepository.Add(lesson);
        lesson.Course = course;
        await dbContext.SaveChangesAsync();

        foreach (var itemModel in builtinLessonModel.Items)
        {
            var item = await lessonItemRepository.GetById(itemModel.Id) 
                ?? throw new InvalidIdException($"Item {itemModel.Id} does not exist.");

            if (item.Type != lesson.Type)
                throw new LessonTypeMismatchException();

            await lessonRepository.AddLessonItemWithOrder(lesson.Id, item, itemModel.OrderInLesson);
        }

        var users = await courseRepository.GetUsers(courseId);
        foreach (var user in users)
        {
            await lessonRepository.AddToUser(lesson.Id, user);
        }

        await dbContext.SaveChangesAsync();
        return mapper.Map<CreateLessonRespModel>(lesson);
    }

    public async Task<CreateLessonRespModel> CreateCustomLesson(CreateCustomLessonModel customLessonModel, int courseId)
    {
        var course = await courseRepository.GetById(courseId)
            ?? throw new InvalidIdException("Course does not exist.");

        if (!await courseRepository.IsEnrolled(courseId))
            throw new UserNotInCourseException();

        var lesson = mapper.Map<Lesson>(customLessonModel);
        lesson.IsCustom = true;
        lesson.Type = LessonType.Vocabulary;
        lessonRepository.Add(lesson);
        lesson.Course = course;
        lesson.AuthorId = roleGuard.User.Id;
        await dbContext.SaveChangesAsync();

        var userLesson = await lessonRepository.GetUserLesson(lesson.Id);

        if (customLessonModel.Items != null)
        {
            foreach (var itemId in customLessonModel.Items.Select(itemModel => itemModel.Id))
            {
                var word = await lessonItemRepository.GetWordById(itemId)
                    ?? throw new InvalidIdException($"Word {itemId} does not exist.");

                if (await lessonRepository.AddLessonItem(lesson.Id, word))
                {
                    var userItem = await lessonItemRepository.GetUserLessonItem(word.Id);
                    if (userItem?.ItemState == LessonItemState.Review)
                    {
                        userLesson.ItemsDone++;
                    }
                }
            }
        }

        userLesson.IsLearned = userLesson.ItemsDone >= userLesson.Lesson.ItemsTotal;

        await lessonRepository.AddToSelf(lesson.Id);

        await dbContext.SaveChangesAsync();
        return mapper.Map<CreateLessonRespModel>(lesson);
    }

    public async Task AddLessonToTopic(int topicId, int lessonId)
    {
        var topic = await topicRepository.GetById(topicId) 
            ?? throw new InvalidIdException("Topic does not exist.");

        await lessonRepository.AddTopic(lessonId, topic);
        var userTopics = await topicRepository.GetUserTopics(topic.Id);
        
        foreach (var userTopic in userTopics)
        {
            if (userTopic.IsEnabled)
            {
                await lessonRepository.EnableLesson(userTopic.UserId, lessonId);
            }
            
            if (await lessonRepository.IsVisible(userTopic.UserId, lessonId))
                userTopic.LessonsActive++;
        }
        
        topic.LessonsTotal++;
        await dbContext.SaveChangesAsync();
    }

    public async Task RemoveLessonFromTopic(int topicId, int lessonId)
    {
        var topic = await topicRepository.GetById(topicId) 
            ?? throw new InvalidIdException("Topic does not exist.");

        await lessonRepository.RemoveTopic(lessonId, topic);
        await dbContext.SaveChangesAsync();
    }

    public async Task<IEnumerable<GetLessonBriefModel>> GetLessonsInCourse(int courseId, LessonFilter filter)
    {
        if (!await courseRepository.IsEnrolled(courseId))
            throw new UserNotInCourseException();

        var courseLessons = await lessonRepository.GetLessonsFromCourse(courseId, filter);
        return mapper.Map<List<GetLessonBriefModel>>(courseLessons);
    }

    public async Task EnableLesson(int lessonId)
    {
        if (await lessonRepository.EnableOwn(lessonId))
        {
            var userTopics = await lessonRepository.GetUserTopics(lessonId);
            foreach (var ut in userTopics)
            {
                ut.LessonsActive++;
                if (ut.LessonsActive == ut.Topic.LessonsTotal)
                    ut.IsEnabled = true;
            }
        }
        
        await dbContext.SaveChangesAsync();
    }

    public async Task DisableLesson(int lessonId)
    {
        if (await lessonRepository.DisableOwn(lessonId))
        {
            var userTopics = await lessonRepository.GetUserTopics(lessonId);
            foreach (var ut in userTopics)
            {
                ut.LessonsActive--;
                if (ut.LessonsActive == 0)
                    ut.IsEnabled = false;
            }
        }
        
        await dbContext.SaveChangesAsync();
    }

    public async Task ChangeFeedback(int courseId, int lessonId, LessonFeedbackModel feedbackModel)
    {
        if (!await courseRepository.IsEnrolled(courseId))
            throw new UserNotInCourseException();

        var lesson = await lessonRepository.GetById(lessonId) 
            ?? throw new InvalidIdException("Lesson does not exist.");

        if (lesson.CourseId != courseId)
            throw new InvalidIdException("No such lesson in this course.");

        var feedback = await lessonRepository.GetFeedback(lessonId);
        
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
            await lessonRepository.AddFeedback(lessonId, newFeedback);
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

        await dbContext.SaveChangesAsync();
    }

    public async Task ModifyLessonStatus(int courseId, int lessonId, LessonStatusModel lessonStatusModel)
    {
        var lesson = await lessonRepository.GetWithItems(lessonId);
        
        if (lesson?.CourseId != courseId)
            throw new InvalidIdException("No such lesson in this course.");

        if (lessonStatusModel.Visible != null)
        {
            if (lessonStatusModel.Visible == true)
            {
                await EnableLesson(lessonId);
            }
            else 
            {
                await DisableLesson(lessonId);
            }
        }
        
        if (lessonStatusModel.Favorite != null)
        {
            await lessonRepository.SetFavorite(lessonId, lessonStatusModel.Favorite.Value);
        }
        
        if (lessonStatusModel.MarkAsLearned == true)
        {
            foreach (var item in lesson.LessonItems)
            {
                var userLessonItem = await lessonItemRepository.GetUserLessonItem(item.Id);

                userLessonItem.Easiness = _configuration.BoostEasiness;
                userLessonItem.Interval = _configuration.BoostInterval;
                userLessonItem.Repetitions = _configuration.BoostRepetitions;
                userLessonItem.DateToReview = DateTime.Today.AddDays(userLessonItem.Interval);
                userLessonItem.ItemState = LessonItemState.Review;
            }
            
            var userLesson = await lessonRepository.GetUserLesson(lessonId);
            userLesson.ItemsDone = lesson.ItemsTotal;
            userLesson.IsLearned = true;
        }
        
        await dbContext.SaveChangesAsync();
    }

    public async Task ModifyCustomLesson(int courseId, int lessonId, ModifyLessonModel modifyLessonModel)
    {
        if (!await courseRepository.IsEnrolled(courseId))
            throw new UserNotInCourseException();

        var lesson = await lessonRepository.GetForUser(lessonId);
        
        if (!lesson.IsCustom)
            throw new AccessDeniedException("You have not created this lesson.");

        if (lesson.CourseId != courseId)
            throw new InvalidIdException("No such lesson in this course.");

        if (modifyLessonModel.Name != null)
        {
            lesson.Name = modifyLessonModel.Name;
        }
        
        if (modifyLessonModel.Description != null)
        {
            lesson.Description = modifyLessonModel.Description;
        }

        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteCustomLesson(int courseId, int lessonId)
    {
        var lesson = await lessonRepository.GetById(lessonId);
        
        if (lesson?.CourseId != courseId)
            throw new InvalidIdException("No such lesson in this course.");

        await lessonRepository.DeleteCustom(lessonId);
        await dbContext.SaveChangesAsync();
    }

    public async Task<GetLessonModel> GetLesson(int courseId, int lessonId)
    {
        if (!await courseRepository.IsEnrolled(courseId))
            throw new UserNotInCourseException();

        var lesson = await lessonRepository.GetForUser(lessonId) 
            ?? throw new InvalidIdException("Lesson does not exist.");

        if (lesson.CourseId != courseId)
            throw new InvalidIdException("No such lesson in this course.");

        var lessonModel = mapper.Map<GetLessonModel>(lesson);
        
        if (await lessonRepository.IsVisibleToSelf(lessonId))
            lessonModel.Visible = true;

        if (await lessonRepository.IsFavorite(lessonId))
            lessonModel.Favorite = true;

        var feedback = await lessonRepository.GetFeedback(lessonId);
        if (feedback != null)
        {
            lessonModel.Feedback = mapper.Map<LessonFeedbackModel>(feedback);
        }
        
        return lessonModel;
    }
}
