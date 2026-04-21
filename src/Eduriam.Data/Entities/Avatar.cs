using Eduriam.Data;
using Eduriam.Data.Entities.Base;
using Eduriam.Data.Enums;

namespace Eduriam.Data.Entities;

public class Avatar : EntityBase
{
    public int UserId { get; set; }
    public virtual User User { get; set; } = default!;

    public AvatarSkinColor SkinColor { get; set; } = ShopAvatarDefaults.SkinColor;
    public AvatarEyes Eyes { get; set; } = ShopAvatarDefaults.Eyes;
    public AvatarEyeColor EyeColor { get; set; } = ShopAvatarDefaults.EyeColor;
    public AvatarExpression Expression { get; set; } = ShopAvatarDefaults.Expression;
    public AvatarHair Hair { get; set; } = ShopAvatarDefaults.Hair;
    public AvatarHairColor HairColor { get; set; } = ShopAvatarDefaults.HairColor;
    public AvatarAccessories Accessories { get; set; } = ShopAvatarDefaults.Accessories;
    public AvatarGlassesColor GlassesColor { get; set; } = ShopAvatarDefaults.GlassesColor;
    public AvatarBeard Beard { get; set; } = ShopAvatarDefaults.Beard;
    public AvatarBeardColor BeardColor { get; set; } = ShopAvatarDefaults.BeardColor;
    public AvatarHeadwear Headwear { get; set; } = ShopAvatarDefaults.Headwear;
    public AvatarClothing Clothing { get; set; } = ShopAvatarDefaults.Clothing;
    public AvatarBackgroundColor BackgroundColor { get; set; } = ShopAvatarDefaults.BackgroundColor;
}
