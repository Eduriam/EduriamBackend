using Eduriam.Application.Models.Lessons;
using Eduriam.Data.Filters;

namespace Eduriam.Application.Services.Contracts;

public interface ILessonService
{
    Task<CreateLessonRespModel> CreateBuiltinLesson(CreateBuiltinLessonModel builtinLessonModel, int courseId);
    Task<CreateLessonRespModel> CreateCustomLesson(CreateCustomLessonModel customLessonModel, int courseId);
    Task AddLessonToTopic(int topicId, int lessonId);
    Task RemoveLessonFromTopic(int topicId, int lessonId);
    Task<IEnumerable<GetLessonBriefModel>> GetLessonsInCourse(int courseId, LessonFilter filter);
    Task EnableLesson(int lessonId);
    Task DisableLesson(int lessonId);
    Task ChangeFeedback(int courseId, int lessonId, LessonFeedbackModel feedbackModel);
    Task ModifyLessonStatus(int courseId, int lessonId, LessonStatusModel lessonStatusModel);
    Task DeleteCustomLesson(int courseId, int lessonId);
    Task<GetLessonModel> GetLesson(int courseId, int lessonId);
    Task ModifyCustomLesson(int courseId, int lessonId, ModifyLessonModel modifyLessonModel);
}