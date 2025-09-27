using Eduriam.Application.Models.Lessons;
using Eduriam.Data.Filters;

namespace Eduriam.Application.Services.Contracts;

public interface ILessonService
{
    Task<CreateLessonRespModel> CreateBuiltinLessonAsync(CreateBuiltinLessonModel builtinLessonModel, int courseId);
    Task<CreateLessonRespModel> CreateCustomLessonAsync(CreateCustomLessonModel customLessonModel, int courseId);
    Task AddLessonToTopicAsync(int topicId, int lessonId);
    Task RemoveLessonFromTopicAsync(int topicId, int lessonId);
    Task<IEnumerable<GetLessonBriefModel>> GetLessonsInCourseAsync(int courseId, LessonFilter filter);
    Task EnableLessonAsync(int lessonId);
    Task DisableLessonAsync(int lessonId);
    Task ChangeFeedbackAsync(int courseId, int lessonId, LessonFeedbackModel feedbackModel);
    Task ModifyLessonStatusAsync(int courseId, int lessonId, LessonStatusModel lessonStatusModel);
    Task DeleteCustomLessonAsync(int courseId, int lessonId);
    Task<GetLessonModel> GetLessonAsync(int courseId, int lessonId);
    Task ModifyCustomLessonAsync(int courseId, int lessonId, ModifyLessonModel modifyLessonModel);
}