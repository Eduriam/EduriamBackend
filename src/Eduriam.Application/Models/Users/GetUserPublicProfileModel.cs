using Eduriam.Application.Models.Achievements;
using Eduriam.Application.Models.Courses.Catalog;
using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Users;

public class GetUserPublicProfileModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Username { get; set; } = default!;
    public AvatarModel Avatar { get; set; } = new();
    public bool IsFollowed { get; set; }
    public int Followers { get; set; }
    public int Following { get; set; }
    public int Streak { get; set; }
    public LeagueType? League { get; set; }
    public IReadOnlyList<ProductCourseModel> Courses { get; set; } = [];
    public IReadOnlyList<UserAchievementModel> Achievements { get; set; } = [];
}
