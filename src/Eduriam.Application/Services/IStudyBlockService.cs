using Eduriam.Application.Models.StudyBlocks;
using Eduriam.Data.Results;

namespace Eduriam.Application.Services;

public interface IStudyBlockService
{
    Task<int> CreateStudyBlockAsync(StudyBlockCreateModel model);
    Task<PagedResult<StudyBlockModel>> GetStudyBlocksAsync(StudyBlockFilter filter);
    Task<StudyBlockModel?> GetStudyBlockByIdAsync(int studyBlockId);
    Task UpdateStudyBlockAsync(int studyBlockId, StudyBlockUpdateModel model);
    Task DeleteStudyBlockAsync(int studyBlockId);
}
