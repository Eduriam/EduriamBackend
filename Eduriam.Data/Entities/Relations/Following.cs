namespace Eduriam.Data.Entities.Relations;

public class Following : EntityBase
{
    public int FollowerId { get; set; }
    public int FolloweeId { get; set; }
}
