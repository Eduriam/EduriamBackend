using Eduriam.Application.DTO;
using Eduriam.Application.DTO.Exercises.Outbound;
using Eduriam.Application.DTO.Lessons;
using Eduriam.Data.Filters;

namespace Eduriam.Application.Services.Contracts
{
    public interface ILearningService
    {
        Task ChangeSelectedLesson(long courseId, long lessonId);
        Task<IEnumerable<GetMapLessonDTO>> GetStudyMap(long courseId, StudyMapFilter filter);
        Task<IEnumerable<GetExerciseDTO>> GetStudySession(long courseId, SessionFilter filter);
        Task<PostSessionRespDTO> PostStudySessionResults(IEnumerable<ExerciseAnswerDTO> exerciseAnswers, long courseId);
    }
}