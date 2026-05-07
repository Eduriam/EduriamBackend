using Eduriam.Data.Entities.Base;
using Eduriam.Data.Enums;

namespace Eduriam.Data.Entities;

public class FeedItem : EntityBase
{
    public int ActorUserId { get; set; }
    public virtual User Actor { get; set; } = default!;
    public FeedMessageType MessageType { get; set; }
    public string PayloadJson { get; set; } = "{}";
    public DateTime PublishedAt { get; set; }
    public virtual ICollection<FeedItemReaction> Reactions { get; set; } = [];
    public virtual ICollection<FeedItemSeen> Seens { get; set; } = [];
}
