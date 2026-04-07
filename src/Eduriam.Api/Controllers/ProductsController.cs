using Eduriam.Application.Models.Courses.Catalog;
using Eduriam.Application.Services;
using Eduriam.Data.Filters;
using Eduriam.Data.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

public class ProductsController(IProductService productService) : BaseApiController
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<PagedResult<CourseCatalogProductModelBase>>> GetProducts([FromQuery] PaginationFilter filter)
    {
        var result = await productService.GetCatalogAsync(filter);
        return Collection(result);
    }

    [AllowAnonymous]
    [HttpGet("{productId:int}")]
    public async Task<ActionResult<CourseCatalogProductModelBase>> GetProductById(int productId)
    {
        var model = await productService.GetByIdAsync(productId);
        return Single(model);
    }
}

