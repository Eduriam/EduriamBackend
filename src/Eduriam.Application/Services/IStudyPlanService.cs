using Eduriam.Application.Models.StudyPlan;

namespace Eduriam.Application.Services;

public interface IStudyPlanService
{
    Task<StudyPlanOverviewModel> GetOverviewAsync();
}
