using Eduriam.Data;
using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Users;

public class UpdateAvatarModel
{
    public AvatarSkinColor? SkinColor { get; set; }
    public AvatarEyes? Eyes { get; set; }
    public AvatarEyeColor? EyeColor { get; set; }
    public AvatarExpression? Expression { get; set; }
    public AvatarHair? Hair { get; set; }
    public AvatarHairColor? HairColor { get; set; }
    public AvatarAccessories? Accessories { get; set; }
    public AvatarGlassesColor? GlassesColor { get; set; }
    public AvatarBeard? Beard { get; set; }
    public AvatarBeardColor? BeardColor { get; set; }
    public AvatarHeadwear? Headwear { get; set; }
    public AvatarClothing? Clothing { get; set; }
    public AvatarBackgroundColor? BackgroundColor { get; set; }

    public static UpdateAvatarModel FromShopDefaults() => new()
    {
        SkinColor = ShopAvatarDefaults.SkinColor,
        Eyes = ShopAvatarDefaults.Eyes,
        EyeColor = ShopAvatarDefaults.EyeColor,
        Expression = ShopAvatarDefaults.Expression,
        Hair = ShopAvatarDefaults.Hair,
        HairColor = ShopAvatarDefaults.HairColor,
        Accessories = ShopAvatarDefaults.Accessories,
        GlassesColor = ShopAvatarDefaults.GlassesColor,
        Beard = ShopAvatarDefaults.Beard,
        BeardColor = ShopAvatarDefaults.BeardColor,
        Headwear = ShopAvatarDefaults.Headwear,
        Clothing = ShopAvatarDefaults.Clothing,
        BackgroundColor = ShopAvatarDefaults.BackgroundColor,
    };
}
