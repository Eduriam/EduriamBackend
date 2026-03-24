using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class Exercise : EntityBase
{
    public int EstimatedTimeMs { get; set; }
    public int AtomId { get; set; }
    public virtual Atom Atom { get; set; } = default!;
}
