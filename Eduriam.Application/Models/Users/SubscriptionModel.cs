using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Users;

public class SubscriptionModel
{
    public DateTime? PeriodStart { get; set; }
    public DateTime? PeriodEnd { get; set; } 
    public SubscriptionStatus Status { get; set; }
}
