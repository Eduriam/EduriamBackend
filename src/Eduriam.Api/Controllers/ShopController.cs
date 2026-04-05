using Eduriam.Application.Models.Shop;
using Eduriam.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

public class ShopController(IShopService shopService) : BaseApiController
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

    [HttpPost("user-items/{userShopItemId:int}/consume")]
    public async Task<IActionResult> Consume(int userShopItemId)
    {
        await shopService.ConsumeStreakFreezeAsync(userShopItemId);
        return NoContent();
    }
}
