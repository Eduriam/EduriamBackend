using Eduriam.Data.Entities.Base;
using Eduriam.Data.Enums;

namespace Eduriam.Data.Entities;

public class Avatar : EntityBase
{
    public int UserId { get; set; }
    public virtual User User { get; set; } = default!;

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
