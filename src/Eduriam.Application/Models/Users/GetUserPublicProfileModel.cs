using Eduriam.Application.Models.Achievements;

namespace Eduriam.Application.Models.Users;

public class GetUserPublicProfileModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Username { get; set; } = default!;
    public AvatarModel? AvatarDefinition { get; set; }
    public bool IsFollowed { get; set; }
    public int Followers { get; set; }
    public int Following { get; set; }
    public int Streak { get; set; }
    public IReadOnlyList<GetUserCourseModel> Courses { get; set; } = [];
    public IReadOnlyList<UserAchievementModel> Achievements { get; set; } = [];
}
