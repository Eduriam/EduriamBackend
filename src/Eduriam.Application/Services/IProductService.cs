using Eduriam.Application.Models.Courses.Catalog;
using Eduriam.Application.Models.Users.Patch;
using Eduriam.Data.Filters;
using Eduriam.Data.Results;

namespace Eduriam.Application.Services;

public interface IProductService
{
    Task<PagedResult<ProductBaseModel>> GetCatalogAsync(PaginationFilter filter);
    Task<ProductBaseModel> GetByIdAsync(int productId);
    Task<IReadOnlyList<ProductBaseModel>> GetByIdsAsync(IReadOnlyList<int> productIds);
    Task<IReadOnlyList<ProductBaseModel>> GetMyProductsAsync();
    Task EnrollMeInProductAsync(int productId);
    Task UnenrollMeFromProductAsync(int productId);
    Task ChangeMyProductAsync(int productId, ChangeUserCoursePatchModel patch);
}

