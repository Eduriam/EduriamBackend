using Eduriam.Application.Models.StudySessions;

namespace Eduriam.Application.Services;

public interface IStudySessionService
{
    Task<StudySessionModel> CreateStudySessionAsync(StudySessionCreateModel model);
    Task SubmitStudySessionResultsAsync(Guid sessionId, StudySessionResultCreateModel model);
}
