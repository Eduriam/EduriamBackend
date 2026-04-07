using Eduriam.Data.Enums;

namespace Eduriam.Data.Entities;

public class ProductPreferences
{
    public int Id { get; set; }
    public int PreferenceId { get; set; }
    public virtual Preferences Preferences { get; set; } = default!;

    public ProductCodingExperience? CodingExperience { get; set; }
    public ProductAreaOfInterest? AreaOfInterest { get; set; }
    public ProductUserGoal? UserGoal { get; set; }
}
