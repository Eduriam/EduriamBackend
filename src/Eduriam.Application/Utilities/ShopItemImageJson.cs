using System.Text.Json;
using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Models.Shop;

namespace Eduriam.Application.Utilities;

public static class ShopItemImageJson
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    public static ShopItemImageModel Parse(string json)
    {
        var model = JsonSerializer.Deserialize<ShopItemImageModel>(json, Options);
        if (model is null || string.IsNullOrWhiteSpace(model.Id))
            throw new HandledException(ErrorCodes.Shop.ShopItemInvalidImage);
        return model;
    }
}
