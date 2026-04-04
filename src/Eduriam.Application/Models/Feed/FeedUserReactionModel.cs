using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Feed;

public class FeedUserReactionModel
{
    public int Id { get; set; }
    public FeedReactionType ReactionType { get; set; }
    public int UserId { get; set; }
    public DateTime ReactedAt { get; set; }
}
