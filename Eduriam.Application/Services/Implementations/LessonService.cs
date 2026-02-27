using AutoMapper;
using Eduriam.Application.Models.Lessons;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Filters;
using Eduriam.Data.Identity;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class LessonService(AppDbContext dbContext, ICurrentUserContext userContext, IMapper mapper) : ILessonService
{

    public async Task<CreateLessonRespModel> CreateBuiltinLessonAsync(CreateBuiltinLessonModel builtinLessonModel, int courseId)
    {
        var course = await dbContext.Courses.FirstOrDefaultAsync(c => c.Id == courseId)
            ?? throw new InvalidIdException("Course does not exist.");

        var lesson = mapper.Map<Lesson>(builtinLessonModel);
        dbContext.Lessons.Add(lesson);
        lesson.Course = course;
        await dbContext.SaveChangesAsync();

        return mapper.Map<CreateLessonRespModel>(lesson);
    }

    public async Task<IEnumerable<GetLessonBriefModel>> GetLessonsInCourseAsync(int courseId, LessonFilter filter)
    {
        var isEnrolled = await dbContext.Courses
            .Where(c => c.Id == courseId)
            .SelectMany(c => c.UserCourses)
            .AnyAsync(uc => uc.UserId == userContext.UserId);

        if (!isEnrolled)
            throw new UserNotInCourseException();

        var courseLessons = await dbContext.Lessons
            .Where(l => l.CourseId == courseId
                && (filter.SearchName == null || l.Name != null && l.Name.Contains(filter.SearchName)))
            .ToListAsync();

        return mapper.Map<List<GetLessonBriefModel>>(courseLessons);
    }

    public async Task ChangeFeedbackAsync(int courseId, int lessonId, LessonFeedbackModel feedbackModel)
    {
        var isEnrolled = await dbContext.Courses
            .Where(c => c.Id == courseId)
            .SelectMany(c => c.UserCourses)
            .AnyAsync(uc => uc.UserId == userContext.UserId);

        if (!isEnrolled)
            throw new UserNotInCourseException();

        var lesson = await dbContext.Lessons.FirstOrDefaultAsync(l => l.Id == lessonId)
            ?? throw new InvalidIdException("Lesson does not exist.");

        if (lesson.CourseId != courseId)
            throw new InvalidIdException("No such lesson in this course.");

        var userLesson = await dbContext.UserLessons
            .Include(ul => ul.Feedback)
            .FirstOrDefaultAsync(e => e.LessonId == lessonId && e.UserId == userContext.UserId)
                ?? throw new InvalidIdException("Lesson does not exist or is not available for this user.");

        var feedback = userLesson.Feedback;

        if (feedback == null)
        {
            var newFeedback = new LessonFeedback();
            if (feedbackModel.State != null)
                newFeedback.State = feedbackModel.State.Value;
            if (feedbackModel.Text != null)
                newFeedback.Text = feedbackModel.Text;
            userLesson.Feedback = newFeedback;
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
        var isEnrolled = await dbContext.Courses
            .Where(c => c.Id == courseId)
            .SelectMany(c => c.UserCourses)
            .AnyAsync(uc => uc.UserId == userContext.UserId);

        if (!isEnrolled)
            throw new UserNotInCourseException();

        var lesson = await dbContext.Lessons
            .FirstOrDefaultAsync(l => l.Id == lessonId)
                ?? throw new InvalidIdException("Lesson does not exist.");

        if (lesson.CourseId != courseId)
            throw new InvalidIdException("No such lesson in this course.");

        var lessonModel = mapper.Map<GetLessonModel>(lesson);

        var userLesson = await dbContext.UserLessons
            .Include(ul => ul.Feedback)
            .FirstOrDefaultAsync(e => e.LessonId == lessonId && e.UserId == userContext.UserId)
                ?? throw new InvalidIdException("Lesson does not exist or is not available for this user.");

        if (userLesson.Feedback != null)
            lessonModel.Feedback = mapper.Map<LessonFeedbackModel>(userLesson.Feedback);

        return lessonModel;
    }

    public async Task<Lesson> GetLessonByIdAsync(int lessonId)
    {
        return await dbContext.Lessons.FirstOrDefaultAsync(l => l.Id == lessonId)
            ?? throw new InvalidIdException("Lesson does not exist.");
    }

    public async Task UpdateLessonAsync(int lessonId, Lesson updateModel)
    {
        var lesson = await dbContext.Lessons.FirstOrDefaultAsync(l => l.Id == lessonId)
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
        var lesson = await dbContext.Lessons.FirstOrDefaultAsync(l => l.Id == lessonId)
            ?? throw new InvalidIdException("Lesson does not exist.");

        dbContext.Lessons.Remove(lesson);
        await dbContext.SaveChangesAsync();
    }
}
