using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class StudySessionStatistics : EntityBase
{
    public DateTime StartedAt { get; set; }
    public DateTime FinishedAt { get; set; }
    public decimal SuccessRate { get; set; }
    public int UserId { get; set; }
    public virtual User User { get; set; } = default!;
}
