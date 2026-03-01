using Eduriam.Application.Models.Sections;
using Eduriam.Data.Results;

namespace Eduriam.Application.Services;

public interface ISectionService
{
    Task<int> CreateSectionAsync(SectionCreateModel model);
    Task<SectionModel?> GetSectionByIdAsync(int sectionId);
    Task UpdateSectionAsync(int sectionId, SectionUpdateModel model);
    Task DeleteSectionAsync(int sectionId);
    Task<PagedResult<SectionModel>> GetSectionsAsync(SectionFilter filter);
}
