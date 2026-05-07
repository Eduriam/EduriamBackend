using Eduriam.Application.Models.Common;
using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Users.Patch;

public class ProductPreferencesPatchModel
{
    public Optional<ProductCodingExperience?> CodingExperience { get; set; }
    public Optional<ProductAreaOfInterest?> AreaOfInterest { get; set; }
    public Optional<ProductUserGoal?> UserGoal { get; set; }
}
