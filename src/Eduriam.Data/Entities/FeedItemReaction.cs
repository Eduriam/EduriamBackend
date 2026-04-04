using Eduriam.Data.Entities.Base;
using Eduriam.Data.Enums;

namespace Eduriam.Data.Entities;

public class FeedItemReaction : EntityBase
{
    public int FeedItemId { get; set; }
    public virtual FeedItem FeedItem { get; set; } = default!;
    public int UserId { get; set; }
    public virtual User User { get; set; } = default!;
    public FeedReactionType ReactionType { get; set; }
    public DateTime ReactedAt { get; set; }
}
