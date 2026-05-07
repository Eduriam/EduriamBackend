using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class LearningStatistics : EntityBase
{
    public DateTime Date { get; set; }
    public int Points { get; set; }
    public int UserId { get; set; }
    public virtual User User { get; set; } = default!;
}
