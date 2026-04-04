using Eduriam.Application.Models.Users;
using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Feed;

public class FeedItemResponseModel
{
    public int Id { get; set; }
    public FeedMessageType Message { get; set; }
    public bool? SeenByUser { get; set; }
    public string Author { get; set; } = default!;
    public AvatarModel? AvatarDefinition { get; set; }
    public IReadOnlyList<FeedReactionGroupModel> Reactions { get; set; } = [];
    public DateTime PublishedAt { get; set; }
    public int? Streak { get; set; }
    public int? AchievementId { get; set; }
    public LeaderboardLeague? League { get; set; }
    public string? CourseName { get; set; }
}
