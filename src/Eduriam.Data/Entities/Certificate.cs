using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class Certificate : EntityBase
{
    public int UserId { get; set; }
    public virtual User User { get; set; } = default!;

    public int UserProductId { get; set; }
    public virtual UserProduct UserProduct { get; set; } = default!;

    public DateTime CreatedAt { get; set; }
}

