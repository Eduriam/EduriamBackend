using Eduriam.Application.Models;
using Eduriam.Application.Models.Exercises.Outbound;
using Eduriam.Application.Models.Lessons;
using Eduriam.Data.Filters;
using Eduriam.Data.Results;

namespace Eduriam.Application.Services;

public interface ILearningService
{
    Task<PagedResult<GetMapLessonModel>> GetStudyMapAsync(int courseId, StudyMapFilter filter);
    Task<IEnumerable<GetExerciseModel>> GetStudySessionAsync(int courseId, SessionFilter filter);
    Task<PostSessionRespModel> PostStudySessionResultsAsync(IEnumerable<ExerciseAnswerModel> exerciseAnswers, int courseId);
}