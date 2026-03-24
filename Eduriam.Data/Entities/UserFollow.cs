using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class UserFollow : EntityBase
{
    public int FollowerId { get; set; }
    public virtual User Follower { get; set; } = default!;
    public int FolloweeId { get; set; }
    public virtual User Followee { get; set; } = default!;
}
