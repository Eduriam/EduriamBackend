using Eduriam.Data.Entities.Base;
using Eduriam.Data.Enums;

namespace Eduriam.Data.Entities;

public class StudyReminderDelivery : EntityBase
{
    public int UserId { get; set; }
    public DateOnly LocalDate { get; set; }
    public ReminderType ReminderType { get; set; } = ReminderType.Study;
    public DateTime DeliveredAt { get; set; }
    public virtual User User { get; set; } = default!;
}
