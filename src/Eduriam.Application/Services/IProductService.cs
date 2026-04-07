using Eduriam.Application.Models.Courses.Catalog;
using Eduriam.Application.Models.Users.Patch;
using Eduriam.Data.Filters;
using Eduriam.Data.Results;

namespace Eduriam.Application.Services;

public interface IProductService
{
    Task<PagedResult<CourseCatalogItemModelBase>> GetCatalogAsync(PaginationFilter filter);
    Task<CourseCatalogItemModelBase> GetByIdAsync(int productId);
    Task<IReadOnlyList<CourseCatalogItemModelBase>> GetMyProductsAsync();
    Task EnrollMeInProductAsync(int productId);
    Task UnenrollMeFromProductAsync(int productId);
    Task ChangeMyProductAsync(int productId, ChangeUserCoursePatchModel patch);
}

