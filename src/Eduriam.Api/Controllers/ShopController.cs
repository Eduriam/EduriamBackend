using Eduriam.Application.Models.Shop;
using Eduriam.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;

namespace Eduriam.Api.Controllers;

public class ShopController(IShopService shopService, IDistributedCache cache) : BaseApiController
{
    [HttpGet("items")]
    public async Task<ActionResult<IReadOnlyList<ShopItemViewModel>>> GetItems()
        => Collection(await shopService.GetItemsAsync());

    [HttpPost("items/{shopItemId:int}/purchase")]
    public async Task<IActionResult> Purchase(int shopItemId)
    {
        await shopService.PurchaseAsync(shopItemId);
        return NoContent();
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Test()
    {
        await cache.SetStringAsync("AA", "BB");

        var data = await cache.GetStringAsync("AA");

        return Ok(data);
    }
}
