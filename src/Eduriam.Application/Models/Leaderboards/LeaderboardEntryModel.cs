using Eduriam.Application.Models.Users;

namespace Eduriam.Application.Models.Leaderboards;

public class LeaderboardEntryModel
{
    public string Id { get; set; } = default!;
    public int Rank { get; set; }
    public string Name { get; set; } = default!;
    public AvatarModel AvatarDefinition { get; set; } = new();
    public int Xp { get; set; }
}
