using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Users;

public class ProductPreferencesModel
{
    public ProductCodingExperience? CodingExperience { get; set; }
    public ProductAreaOfInterest? AreaOfInterest { get; set; }
    public ProductUserGoal? UserGoal { get; set; }
}
