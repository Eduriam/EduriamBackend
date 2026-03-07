using Eduriam.Application.Models;
using Eduriam.Application.Models.Exercises;
using Eduriam.Data.Filters;

namespace Eduriam.Application.Services;

public interface ILearningService
{
    Task<IEnumerable<GetExerciseModel>> GetStudySessionAsync(int courseId, SessionFilter filter);
    Task<PostSessionRespModel> PostStudySessionResultsAsync(IEnumerable<ExerciseAnswerModel> exerciseAnswers, int courseId);
}
