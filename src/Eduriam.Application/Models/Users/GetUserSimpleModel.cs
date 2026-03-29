namespace Eduriam.Application.Models.Users;

public class GetUserSimpleModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Username { get; set; } = default!;
    public AvatarModel? AvatarDefinition { get; set; }
    public bool IsFollowed { get; set; }
}
