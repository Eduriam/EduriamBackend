using Eduriam.Data.Entities.Enums;

namespace Eduriam.Application.Models.Subscriptions;

public class GetSubscriptionModel
{
    public SubscriptionStatus? Status { get; set; }
    public DateTime? CurrentPeriodEnd { get; set; }
}