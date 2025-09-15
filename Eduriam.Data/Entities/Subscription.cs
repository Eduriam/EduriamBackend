using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Eduriam.Data.Entities.Enums;

namespace Eduriam.Data.Entities
{
    [Table("Subscription")]
    public class Subscription : EntityBase
    {
        public string? StripeCustomerId { get; set; }
        public string? StripeSubscriptionId { get; set; }
        public SubscriptionStatus? Status {  get; set; }
        [JsonIgnore]
        public string UserId { get; set; }
        [JsonIgnore]
        public User User { get; set; } = null!;
    }
}
