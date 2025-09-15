using Eduriam.Data.Entities.Enums;

namespace Eduriam.Application.DTO.Subscriptions
{
    public class GetSubscriptionDTO
    {
        public SubscriptionStatus? Status { get; set; }
        public DateTime? CurrentPeriodEnd { get; set; }
    }
}
