using Eduriam.Application.Models.Courses.Catalog;
using Eduriam.Data.Filters;
using Eduriam.Data.Results;

namespace Eduriam.Application.Services;

public interface ICourseCatalogService
{
    Task<PagedResult<CourseCatalogItemModelBase>> GetCatalogAsync(PaginationFilter filter);
    Task<CourseCatalogItemModelBase> GetByIdAsync(int id, CourseCatalogItemKind kind);
}
