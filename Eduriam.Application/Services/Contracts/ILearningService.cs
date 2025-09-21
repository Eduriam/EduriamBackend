using Eduriam.Application.Models;
using Eduriam.Application.Models.Exercises.Outbound;
using Eduriam.Application.Models.Lessons;
using Eduriam.Data.Filters;

namespace Eduriam.Application.Services.Contracts;

public interface ILearningService
{
    Task ChangeSelectedLesson(long courseId, long lessonId);
    Task<IEnumerable<GetMapLessonModel>> GetStudyMap(long courseId, StudyMapFilter filter);
    Task<IEnumerable<GetExerciseModel>> GetStudySession(long courseId, SessionFilter filter);
    Task<PostSessionRespModel> PostStudySessionResults(IEnumerable<ExerciseAnswerModel> exerciseAnswers, long courseId);
}