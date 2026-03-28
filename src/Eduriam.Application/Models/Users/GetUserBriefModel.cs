namespace Eduriam.Application.Models.Users;

public class GetUserBriefModel
{
    public int Id { get; set; }
    public string? Username { get; set; }
    public string? Name { get; set; }
    public string? ProfileImageUrl { get; set; }
    public bool IsFollowed { get; set; }
}