using Eduriam.Data.Entities.Base;
using Eduriam.Data.Enums;

namespace Eduriam.Data.Entities;

public class Subscription : EntityBase
{
    public const int UnsubscribeReasonMaxLength = 500;

    public string StripeCustomerId { get; set; } = default!;
    public string StripeSubscriptionId { get; set; } = default!;
    public DateTime? BoughtAt { get; set; }
    public DateTime? PeriodStart { get; set; }
    public DateTime? PeriodEnd { get; set; }
    public SubscriptionStatus Status {  get; set; }
    public int UserId { get; set; }
    public virtual User User { get; set; } = default!;
}
