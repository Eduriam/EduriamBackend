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

    public async Task<CreateLessonRespModel> CreateBuiltinLessonAsync(CreateBuiltinLessonModel builtinLessonModel, int courseId)
    {
        var course = await courseRepository.GetByIdAsync(courseId) 
            ?? throw new InvalidIdException("Course does not exist.");

        var lesson = mapper.Map<Lesson>(builtinLessonModel);
        lesson.IsCustom = false;
        lessonRepository.Add(lesson);
        lesson.Course = course;
        await dbContext.SaveChangesAsync();

        foreach (var itemModel in builtinLessonModel.Items)
        {
            var item = await lessonItemRepository.GetByIdAsync(itemModel.Id) 
                ?? throw new InvalidIdException($"Item {itemModel.Id} does not exist.");

            if (item.Type != lesson.Type)
                throw new LessonTypeMismatchException();

            await lessonRepository.AddLessonItemWithOrderAsync(lesson.Id, item, itemModel.OrderInLesson);
        }

        var users = await courseRepository.GetUsersAsync(courseId);
        foreach (var user in users)
        {
            await lessonRepository.AddToUserAsync(lesson.Id, user);
        }

        await dbContext.SaveChangesAsync();
        return mapper.Map<CreateLessonRespModel>(lesson);
    }

    public async Task<CreateLessonRespModel> CreateCustomLessonAsync(CreateCustomLessonModel customLessonModel, int courseId)
    {
        var course = await courseRepository.GetByIdAsync(courseId)
            ?? throw new InvalidIdException("Course does not exist.");

        if (!await courseRepository.IsEnrolledAsync(courseId))
            throw new UserNotInCourseException();

        var lesson = mapper.Map<Lesson>(customLessonModel);
        lesson.IsCustom = true;
        lesson.Type = LessonType.Vocabulary;
        lessonRepository.Add(lesson);
        lesson.Course = course;
        lesson.AuthorId = roleGuard.User.Id;
        await dbContext.SaveChangesAsync();

        var userLesson = await lessonRepository.GetUserLessonAsync(lesson.Id);

        if (customLessonModel.Items != null)
        {
            foreach (var itemId in customLessonModel.Items.Select(itemModel => itemModel.Id))
            {
                var word = await lessonItemRepository.GetWordByIdAsync(itemId)
                    ?? throw new InvalidIdException($"Word {itemId} does not exist.");

                if (await lessonRepository.AddLessonItemAsync(lesson.Id, word))
                {
                    var userItem = await lessonItemRepository.GetUserLessonItemAsync(word.Id);
                    if (userItem?.ItemState == LessonItemState.Review)
                    {
                        userLesson.ItemsDone++;
                    }
                }
            }
        }

        userLesson.IsLearned = userLesson.ItemsDone >= userLesson.Lesson.ItemsTotal;

        await lessonRepository.AddToSelfAsync(lesson.Id);

        await dbContext.SaveChangesAsync();
        return mapper.Map<CreateLessonRespModel>(lesson);
    }

    public async Task AddLessonToTopicAsync(int topicId, int lessonId)
    {
        var topic = await topicRepository.GetByIdAsync(topicId) 
            ?? throw new InvalidIdException("Topic does not exist.");

        await lessonRepository.AddTopicAsync(lessonId, topic);
        var userTopics = await topicRepository.GetUserTopicsAsync(topic.Id);
        
        foreach (var userTopic in userTopics)
        {
            if (userTopic.IsEnabled)
            {
                await lessonRepository.EnableLessonAsync(userTopic.UserId, lessonId);
            }
            
            if (await lessonRepository.IsVisibleAsync(userTopic.UserId, lessonId))
                userTopic.LessonsActive++;
        }
        
        topic.LessonsTotal++;
        await dbContext.SaveChangesAsync();
    }

    public async Task RemoveLessonFromTopicAsync(int topicId, int lessonId)
    {
        var topic = await topicRepository.GetByIdAsync(topicId) 
            ?? throw new InvalidIdException("Topic does not exist.");

        await lessonRepository.RemoveTopicAsync(lessonId, topic);
        await dbContext.SaveChangesAsync();
    }

    public async Task<IEnumerable<GetLessonBriefModel>> GetLessonsInCourseAsync(int courseId, LessonFilter filter)
    {
        if (!await courseRepository.IsEnrolledAsync(courseId))
            throw new UserNotInCourseException();

        var courseLessons = await lessonRepository.GetLessonsFromCourseAsync(courseId, filter);
        return mapper.Map<List<GetLessonBriefModel>>(courseLessons);
    }

    public async Task EnableLessonAsync(int lessonId)
    {
        if (await lessonRepository.EnableOwnAsync(lessonId))
        {
            var userTopics = await lessonRepository.GetUserTopicsAsync(lessonId);
            foreach (var ut in userTopics)
            {
                ut.LessonsActive++;
                if (ut.LessonsActive == ut.Topic.LessonsTotal)
                    ut.IsEnabled = true;
            }
        }
        
        await dbContext.SaveChangesAsync();
    }

    public async Task DisableLessonAsync(int lessonId)
    {
        if (await lessonRepository.DisableOwnAsync(lessonId))
        {
            var userTopics = await lessonRepository.GetUserTopicsAsync(lessonId);
            foreach (var ut in userTopics)
            {
                ut.LessonsActive--;
                if (ut.LessonsActive == 0)
                    ut.IsEnabled = false;
            }
        }
        
        await dbContext.SaveChangesAsync();
    }

    public async Task ChangeFeedbackAsync(int courseId, int lessonId, LessonFeedbackModel feedbackModel)
    {
        if (!await courseRepository.IsEnrolledAsync(courseId))
            throw new UserNotInCourseException();

        var lesson = await lessonRepository.GetByIdAsync(lessonId) 
            ?? throw new InvalidIdException("Lesson does not exist.");

        if (lesson.CourseId != courseId)
            throw new InvalidIdException("No such lesson in this course.");

        var feedback = await lessonRepository.GetFeedbackAsync(lessonId);
        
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
            await lessonRepository.AddFeedbackAsync(lessonId, newFeedback);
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

    public async Task ModifyLessonStatusAsync(int courseId, int lessonId, LessonStatusModel lessonStatusModel)
    {
        var lesson = await lessonRepository.GetWithItemsAsync(lessonId);
        
        if (lesson?.CourseId != courseId)
            throw new InvalidIdException("No such lesson in this course.");

        if (lessonStatusModel.Visible != null)
        {
            if (lessonStatusModel.Visible == true)
            {
                await EnableLessonAsync(lessonId);
            }
            else 
            {
                await DisableLessonAsync(lessonId);
            }
        }
        
        if (lessonStatusModel.Favorite != null)
        {
            await lessonRepository.SetFavoriteAsync(lessonId, lessonStatusModel.Favorite.Value);
        }
        
        if (lessonStatusModel.MarkAsLearned == true)
        {
            foreach (var item in lesson.LessonItems)
            {
                var userLessonItem = await lessonItemRepository.GetUserLessonItemAsync(item.Id);

                userLessonItem.Easiness = _configuration.BoostEasiness;
                userLessonItem.Interval = _configuration.BoostInterval;
                userLessonItem.Repetitions = _configuration.BoostRepetitions;
                userLessonItem.DateToReview = DateTime.Today.AddDays(userLessonItem.Interval);
                userLessonItem.ItemState = LessonItemState.Review;
            }
            
            var userLesson = await lessonRepository.GetUserLessonAsync(lessonId);
            userLesson.ItemsDone = lesson.ItemsTotal;
            userLesson.IsLearned = true;
        }
        
        await dbContext.SaveChangesAsync();
    }

    public async Task ModifyCustomLessonAsync(int courseId, int lessonId, ModifyLessonModel modifyLessonModel)
    {
        if (!await courseRepository.IsEnrolledAsync(courseId))
            throw new UserNotInCourseException();

        var lesson = await lessonRepository.GetForUserAsync(lessonId);
        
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

    public async Task DeleteCustomLessonAsync(int courseId, int lessonId)
    {
        var lesson = await lessonRepository.GetByIdAsync(lessonId);
        
        if (lesson?.CourseId != courseId)
            throw new InvalidIdException("No such lesson in this course.");

        await lessonRepository.DeleteCustomAsync(lessonId);
        await dbContext.SaveChangesAsync();
    }

    public async Task<GetLessonModel> GetLessonAsync(int courseId, int lessonId)
    {
        if (!await courseRepository.IsEnrolledAsync(courseId))
            throw new UserNotInCourseException();

        var lesson = await lessonRepository.GetForUserAsync(lessonId) 
            ?? throw new InvalidIdException("Lesson does not exist.");

        if (lesson.CourseId != courseId)
            throw new InvalidIdException("No such lesson in this course.");

        var lessonModel = mapper.Map<GetLessonModel>(lesson);
        
        if (await lessonRepository.IsVisibleToSelfAsync(lessonId))
            lessonModel.Visible = true;

        if (await lessonRepository.IsFavoriteAsync(lessonId))
            lessonModel.Favorite = true;

        var feedback = await lessonRepository.GetFeedbackAsync(lessonId);
        if (feedback != null)
        {
            lessonModel.Feedback = mapper.Map<LessonFeedbackModel>(feedback);
        }
        
        return lessonModel;
    }
}
