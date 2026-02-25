using Eduriam.Application.Models.Lessons;
using Eduriam.Data.Entities;
using Eduriam.Data.Filters;

namespace Eduriam.Application.Services;

public interface ILessonService
{
    Task<CreateLessonRespModel> CreateBuiltinLessonAsync(CreateBuiltinLessonModel builtinLessonModel, int courseId);
    Task<IEnumerable<GetLessonBriefModel>> GetLessonsInCourseAsync(int courseId, LessonFilter filter);
    Task ChangeFeedbackAsync(int courseId, int lessonId, LessonFeedbackModel feedbackModel);
    Task<GetLessonModel> GetLessonAsync(int courseId, int lessonId);
    Task<Lesson> GetLessonByIdAsync(int lessonId);
    Task UpdateLessonAsync(int lessonId, Lesson updateModel);
    Task DeleteLessonAsync(int lessonId);
}