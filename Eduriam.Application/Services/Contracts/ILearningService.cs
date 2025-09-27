using Eduriam.Application.Models;
using Eduriam.Application.Models.Exercises.Outbound;
using Eduriam.Application.Models.Lessons;
using Eduriam.Data.Filters;

namespace Eduriam.Application.Services.Contracts;

public interface ILearningService
{
    Task ChangeSelectedLessonAsync(int courseId, int lessonId);
    Task<IEnumerable<GetMapLessonModel>> GetStudyMapAsync(int courseId, StudyMapFilter filter);
    Task<IEnumerable<GetExerciseModel>> GetStudySessionAsync(int courseId, SessionFilter filter);
    Task<PostSessionRespModel> PostStudySessionResultsAsync(IEnumerable<ExerciseAnswerModel> exerciseAnswers, int courseId);
}