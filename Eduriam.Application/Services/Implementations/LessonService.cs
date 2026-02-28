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

    public async Task<int> CreateLessonAsync(CreateLessonModel model)
    {
        var section = await dbContext.Sections.FirstOrDefaultAsync(s => s.Id == model.SectionId)
            ?? throw new InvalidIdException("Section does not exist.");

        var lesson = new Lesson
        {
            Name = model.Name,
            Description = model.Description,
            BackgroundImageUrl = model.BackgroundImageUrl,
            Order = model.Order,
            SectionId = section.Id
        };
        dbContext.Lessons.Add(lesson);
        await dbContext.SaveChangesAsync();

        return lesson.Id;
    }

    public async Task<IEnumerable<GetLessonBriefModel>> GetLessonsInSectionAsync(int sectionId)
    {
        if (await dbContext.Sections.AnyAsync(s => s.Id == sectionId))
        {
            throw new InvalidIdException("Section does not exist.");
        }

        var lessons = await dbContext.Lessons
            .Where(l => l.SectionId == sectionId)
            .OrderBy(l => l.Order)
            .ToListAsync();

        return mapper.Map<List<GetLessonBriefModel>>(lessons);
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

        if (lesson.Section.Chapter.CourseId != courseId)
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

        if (lesson.Section.Chapter.CourseId != courseId)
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

    public async Task<Lesson?> GetLessonByIdAsync(int lessonId)
    {
        return await dbContext.Lessons.FirstOrDefaultAsync(l => l.Id == lessonId);
    }

    public async Task UpdateLessonAsync(int lessonId, UpdateLessonModel model)
    {
        var lesson = await dbContext.Lessons.FirstOrDefaultAsync(l => l.Id == lessonId)
            ?? throw new InvalidIdException("Lesson does not exist.");

        lesson.Name = model.Name;
        lesson.Description = model.Description;
        lesson.BackgroundImageUrl = model.BackgroundImageUrl;
        lesson.Order = model.Order;

        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteLessonAsync(int lessonId)
    {
        var lesson = await dbContext.Lessons.FirstOrDefaultAsync(l => l.Id == lessonId);

        if (lesson is null)
        {
            return;
        }

        dbContext.Lessons.Remove(lesson);
        await dbContext.SaveChangesAsync();
    }
}
