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

public class LessonService(ILessonRepository lessonRepository, ICourseRepository courseRepository, ILessonItemRepository lessonItemRepository,
    AppDbContenxt dbContext, IMapper mapper, IOptions<LearningOptions> configuration,
    IRoleGuard roleGuard) : ILessonService
{
    private readonly LearningOptions _configuration = configuration.Value;

    public async Task<CreateLessonRespModel> CreateBuiltinLessonAsync(CreateBuiltinLessonModel builtinLessonModel, int courseId)
    {
        var course = await courseRepository.GetByIdAsync(courseId) 
            ?? throw new InvalidIdException("Course does not exist.");

        var lesson = mapper.Map<Lesson>(builtinLessonModel);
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

    public async Task<IEnumerable<GetLessonBriefModel>> GetLessonsInCourseAsync(int courseId, LessonFilter filter)
    {
        if (!await courseRepository.IsEnrolledAsync(courseId))
            throw new UserNotInCourseException();

        var courseLessons = await lessonRepository.GetLessonsFromCourseAsync(courseId, filter);
        return mapper.Map<List<GetLessonBriefModel>>(courseLessons);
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

    public async Task<GetLessonModel> GetLessonAsync(int courseId, int lessonId)
    {
        if (!await courseRepository.IsEnrolledAsync(courseId))
            throw new UserNotInCourseException();

        var lesson = await lessonRepository.GetForUserAsync(lessonId) 
            ?? throw new InvalidIdException("Lesson does not exist.");

        if (lesson.CourseId != courseId)
            throw new InvalidIdException("No such lesson in this course.");

        var lessonModel = mapper.Map<GetLessonModel>(lesson);

        var feedback = await lessonRepository.GetFeedbackAsync(lessonId);
        if (feedback != null)
        {
            lessonModel.Feedback = mapper.Map<LessonFeedbackModel>(feedback);
        }
        
        return lessonModel;
    }
}
