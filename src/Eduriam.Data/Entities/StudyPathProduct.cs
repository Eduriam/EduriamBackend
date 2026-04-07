using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class StudyPathProduct : EntityBase
{
    public int ParentProductId { get; set; }
    public virtual Product ParentProduct { get; set; } = default!;
    public int ProductId { get; set; }
    public virtual Product MemberProduct { get; set; } = default!;
    public int Order { get; set; }
}
