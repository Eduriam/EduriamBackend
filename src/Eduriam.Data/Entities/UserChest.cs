using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class UserChest : EntityBase
{
    public int UserId { get; set; }
    public virtual User User { get; set; } = default!;

    public int ChestId { get; set; }
    public virtual Chest Chest { get; set; } = default!;

    public int LessonId { get; set; }
    public virtual Lesson Lesson { get; set; } = default!;

    public int Value { get; set; }
    public DateTime AwardedAt { get; set; }
    public DateTime? OpenedAt { get; set; }
    public DateTime? DoubledAt { get; set; }
}

