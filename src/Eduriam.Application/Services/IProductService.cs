using Eduriam.Application.Models.Courses.Catalog;
using Eduriam.Application.Models.Users.Patch;
using Eduriam.Data.Filters;
using Eduriam.Data.Results;

namespace Eduriam.Application.Services;

public interface IProductService
{
    Task<PagedResult<CourseCatalogProductModelBase>> GetCatalogAsync(PaginationFilter filter);
    Task<CourseCatalogProductModelBase> GetByIdAsync(int productId);
    Task<IReadOnlyList<CourseCatalogProductModelBase>> GetMyProductsAsync();
    Task EnrollMeInProductAsync(int productId);
    Task UnenrollMeFromProductAsync(int productId);
    Task ChangeMyProductAsync(int productId, ChangeUserCoursePatchModel patch);
}

