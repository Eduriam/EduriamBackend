using Eduriam.Application.Models.Sections;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Services;

public interface ISectionService
{
    Task<int> CreateSectionAsync(CreateSectionModel model);
    Task<IEnumerable<Section>> GetSectionsInChapterAsync(int chapterId);
    Task<Section?> GetSectionByIdAsync(int sectionId);
    Task UpdateSectionAsync(int sectionId, UpdateSectionModel model);
    Task DeleteSectionAsync(int sectionId);
}
