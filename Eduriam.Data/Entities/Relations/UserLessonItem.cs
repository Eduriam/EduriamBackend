using Eduriam.Data.Entities.Enums;

namespace Eduriam.Data.Entities.Relations;

public class UserLessonItem : EntityBase
{
    public int UserId { get; set; }
    public virtual User User { get; set; } = default!;
    public int LessonItemId { get; set; }
    public virtual LessonItem LessonItem { get; set; } = default!;
    public bool IsFavorite { get; set; }
    public int Repetitions { get; set; }
    public int Interval { get; set; }
    public DateTime? DateToReview { get; set; }
    public double Easiness { get; set; }
    public LessonItemState ItemState { get; set; }
}
