using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class FeedItemSeen : EntityBase
{
    public int FeedItemId { get; set; }
    public virtual FeedItem FeedItem { get; set; } = default!;
    public int ViewerUserId { get; set; }
    public virtual User Viewer { get; set; } = default!;
}
