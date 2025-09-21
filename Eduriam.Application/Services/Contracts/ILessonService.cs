using Eduriam.Application.Models.Lessons;
using Eduriam.Data.Filters;

namespace Eduriam.Application.Services.Contracts;

public interface ILessonService
{
    Task<CreateLessonRespModel> CreateBuiltinLesson(CreateBuiltinLessonModel builtinLessonModel, long courseId);
    Task<CreateLessonRespModel> CreateCustomLesson(CreateCustomLessonModel customLessonModel, long courseId);
    Task AddLessonToTopic(long topicId, long lessonId);
    Task RemoveLessonFromTopic(long topicId, long lessonId);
    Task<IEnumerable<GetLessonBriefModel>> GetLessonsInCourse(long courseId, LessonFilter filter);
    Task EnableLesson(long lessonId);
    Task DisableLesson(long lessonId);
    Task ChangeFeedback(long courseId, long lessonId, LessonFeedbackModel feedbackModel);
    Task ModifyLessonStatus(long courseId, long lessonId, LessonStatusModel lessonStatusModel);
    Task DeleteCustomLesson(long courseId, long lessonId);
    Task<GetLessonModel> GetLesson(long courseId, long lessonId);
    Task ModifyCustomLesson(long courseId, long lessonId, ModifyLessonModel modifyLessonModel);
}