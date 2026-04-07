using Eduriam.Application.Models.Common;
using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Users.Patch;

public class UpdateAvatarPatchModel
{
    public Optional<AvatarSkinColor?> SkinColor { get; set; }
    public Optional<AvatarEyes?> Eyes { get; set; }
    public Optional<AvatarEyeColor?> EyeColor { get; set; }
    public Optional<AvatarExpression?> Expression { get; set; }
    public Optional<AvatarHair?> Hair { get; set; }
    public Optional<AvatarHairColor?> HairColor { get; set; }
    public Optional<AvatarAccessories?> Accessories { get; set; }
    public Optional<AvatarGlassesColor?> GlassesColor { get; set; }
    public Optional<AvatarBeard?> Beard { get; set; }
    public Optional<AvatarBeardColor?> BeardColor { get; set; }
    public Optional<AvatarHeadwear?> Headwear { get; set; }
    public Optional<AvatarClothing?> Clothing { get; set; }
    public Optional<AvatarBackgroundColor?> BackgroundColor { get; set; }
}

