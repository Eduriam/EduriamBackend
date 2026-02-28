using Eduriam.Application.Models.Chapters;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Services;

public interface IChapterService
{
    Task<int> CreateChapterAsync(CreateChapterModel model);
    Task<IEnumerable<Chapter>> GetChaptersInCourseAsync(int courseId);
    Task<Chapter?> GetChapterByIdAsync(int chapterId);
    Task UpdateChapterAsync(int chapterId, UpdateChapterModel model);
    Task DeleteChapterAsync(int chapterId);
}
