using Eduriam.Data.Entities.Base;
using Eduriam.Data.Enums;

namespace Eduriam.Data.Entities;

public class UserAtomProgress : EntityBase
{
    public int UserId { get; set; }
    public virtual User User { get; set; } = default!;
    public int AtomId { get; set; }
    public virtual Atom Atom { get; set; } = default!;
    public int Repetitions { get; set; }
    public int Interval { get; set; }
    public DateTime? DateToReview { get; set; }
    public double Easiness { get; set; }
    public LessonItemState ItemState { get; set; }
}
