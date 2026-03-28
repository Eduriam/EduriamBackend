namespace Eduriam.Application.Models.Users;

public class GetUserPublicModel
{
    public int Id { get; set; }
    public string? Username { get; set; }
    public string? Name { get; set; }
    public string? ProfileImageUrl { get; set; }
    public int? Streak { get; set; }
    public int? Level { get; set; }
    public bool IsFollowed { get; set; }
    public int Followers { get; set; }
    public int Following {  get; set; }
    public List<LearningStatModel>? LearningStats { get; set; }
    public AvatarModel? Avatar { get; set; }
}