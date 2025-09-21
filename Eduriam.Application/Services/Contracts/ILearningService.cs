using Eduriam.Application.Models;
using Eduriam.Application.Models.Exercises.Outbound;
using Eduriam.Application.Models.Lessons;
using Eduriam.Data.Filters;

namespace Eduriam.Application.Services.Contracts;

public interface ILearningService
{
    Task ChangeSelectedLesson(int courseId, int lessonId);
    Task<IEnumerable<GetMapLessonModel>> GetStudyMap(int courseId, StudyMapFilter filter);
    Task<IEnumerable<GetExerciseModel>> GetStudySession(int courseId, SessionFilter filter);
    Task<PostSessionRespModel> PostStudySessionResults(IEnumerable<ExerciseAnswerModel> exerciseAnswers, int courseId);
}