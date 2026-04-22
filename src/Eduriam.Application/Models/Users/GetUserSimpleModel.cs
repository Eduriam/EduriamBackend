namespace Eduriam.Application.Models.Users;

public class GetUserSimpleModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Username { get; set; } = default!;
    public AvatarModel Avatar { get; set; } = new();
    public bool IsFollowed { get; set; }
}
