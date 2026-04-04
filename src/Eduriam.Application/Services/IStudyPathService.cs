using Eduriam.Application.Models.StudyPaths;
using Eduriam.Data.Filters;
using Eduriam.Data.Results;

namespace Eduriam.Application.Services;

public interface IStudyPathService
{
    Task<int> CreateStudyPathAsync(StudyPathCreateModel model);
    Task<PagedResult<StudyPathListItemModel>> GetStudyPathsAsync(PaginationFilter filter);
    Task<StudyPathDetailModel?> GetStudyPathByIdAsync(int studyPathId);
    Task UpdateStudyPathAsync(int studyPathId, StudyPathUpdateModel model);
    Task DeleteStudyPathAsync(int studyPathId);
}
