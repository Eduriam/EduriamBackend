using Eduriam.Data.Entities.Base;
using Eduriam.Data.Enums;

namespace Eduriam.Data.Entities;

public class ProductTag : EntityBase
{
    public int ProductId { get; set; }
    public virtual Product Product { get; set; } = default!;
    public ProductPreferenceDimension Dimension { get; set; }
    public int Value { get; set; }
}
