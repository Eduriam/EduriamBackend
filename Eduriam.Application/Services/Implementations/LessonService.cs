using AutoMapper;
using Eduriam.Application.Models.Lessons;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Filters;
using Eduriam.Data.Repositories.Contracts;

namespace Eduriam.Application.Services.Implementations;

public class LessonService(ILessonRepository lessonRepository, ICourseRepository courseRepository,
    AppDbContext dbContext, IMapper mapper) : ILessonService
{

    public async Task<CreateLessonRespModel> CreateBuiltinLessonAsync(CreateBuiltinLessonModel builtinLessonModel, int courseId)
    {
        var course = await courseRepository.GetByIdAsync(courseId) 
            ?? throw new InvalidIdException("Course does not exist.");

        var lesson = mapper.Map<Lesson>(builtinLessonModel);
        lessonRepository.Add(lesson);
        lesson.Course = course;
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
                newFeedback.State = feedbackModel.State.Value;
            if (feedbackModel.Text != null)
                newFeedback.Text = feedbackModel.Text;
            await lessonRepository.AddFeedbackAsync(lessonId, newFeedback);
        }
        else
        {
            if (feedbackModel.State != null)
                feedback.State = feedbackModel.State.Value;
            if (feedbackModel.Text != null)
                feedback.Text = feedbackModel.Text;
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
            lessonModel.Feedback = mapper.Map<LessonFeedbackModel>(feedback);
        
        return lessonModel;
    }

    public async Task<Lesson> GetLessonByIdAsync(int lessonId)
    {
        return await lessonRepository.GetByIdAsync(lessonId)
            ?? throw new InvalidIdException("Lesson does not exist.");
    }

    public async Task UpdateLessonAsync(int lessonId, Lesson updateModel)
    {
        var lesson = await lessonRepository.GetByIdAsync(lessonId)
            ?? throw new InvalidIdException("Lesson does not exist.");

        lesson.Name = updateModel.Name;
        lesson.Description = updateModel.Description;
        lesson.BackgroundImageUrl = updateModel.BackgroundImageUrl;
        lesson.Icon = updateModel.Icon;
        lesson.Order = updateModel.Order;

        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteLessonAsync(int lessonId)
    {
        var lesson = await lessonRepository.GetByIdAsync(lessonId)
            ?? throw new InvalidIdException("Lesson does not exist.");

        lessonRepository.Remove(lesson);
        await dbContext.SaveChangesAsync();
    }
}
