using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class ProductPrerequisite : EntityBase
{
    public int ProductId { get; set; }
    public virtual Product Product { get; set; } = default!;

    public int PrerequisiteProductId { get; set; }
    public virtual Product PrerequisiteProduct { get; set; } = default!;
}
