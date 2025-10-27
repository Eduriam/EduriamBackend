using Eduriam.Application.Models.Lessons;
using Eduriam.Data.Filters;

namespace Eduriam.Application.Services.Contracts;

public interface ILessonService
{
    Task<CreateLessonRespModel> CreateBuiltinLessonAsync(CreateBuiltinLessonModel builtinLessonModel, int courseId);
    Task<IEnumerable<GetLessonBriefModel>> GetLessonsInCourseAsync(int courseId, LessonFilter filter);
    Task ChangeFeedbackAsync(int courseId, int lessonId, LessonFeedbackModel feedbackModel);
    Task ModifyLessonStatusAsync(int courseId, int lessonId, LessonStatusModel lessonStatusModel);
    Task<GetLessonModel> GetLessonAsync(int courseId, int lessonId);
}