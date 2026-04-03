using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Shop;

public class ShopItemImageModel
{
    public string Id { get; set; } = default!;
    public ShopImageKind Kind { get; set; }
    public ShopIllustrationSubset? Illustration { get; set; }
    public ShopAvatarSubset? Avatar { get; set; }
}

public class ShopIllustrationSubset
{
    public ShopIllustrationKind Kind { get; set; }
}

public class ShopAvatarSubset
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
}
