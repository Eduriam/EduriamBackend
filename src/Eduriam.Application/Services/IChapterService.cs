using Eduriam.Application.Models.Chapters;
using Eduriam.Data.Results;

namespace Eduriam.Application.Services;

public interface IChapterService
{
    Task<int> CreateChapterAsync(ChapterCreateModel model);
    Task<ChapterModel?> GetChapterByIdAsync(int chapterId);
    Task UpdateChapterAsync(int chapterId, ChapterUpdateModel model);
    Task DeleteChapterAsync(int chapterId);
    Task<PagedResult<ChapterModel>> GetChaptersAsync(ChapterFilter filter);
}
