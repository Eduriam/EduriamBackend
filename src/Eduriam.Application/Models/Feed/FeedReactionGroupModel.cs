using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Feed;

public class FeedReactionGroupModel
{
    public FeedReactionType ReactionType { get; set; }
    public int Count { get; set; }
    public IReadOnlyList<FeedUserReactionModel> UserReactions { get; set; } = [];
}
