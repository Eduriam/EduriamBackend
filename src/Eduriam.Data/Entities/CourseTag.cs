using Eduriam.Data.Entities.Base;
using Eduriam.Data.Enums;

namespace Eduriam.Data.Entities;

public class CourseTag : EntityBase
{
    public int CourseId { get; set; }
    public virtual Course Course { get; set; } = default!;

    public CoursePreferenceDimension Dimension { get; set; }
    public int Value { get; set; }
}
