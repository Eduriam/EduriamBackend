namespace Eduriam.Application.Models.Users;

public class GetUserModel
{
    public int Id { get; set; }
    public string Username { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? ProfileImageUrl { get; set; }
    public int Streak { get; set; }
    public decimal Balance { get; set; }
    public DateTime? LastSessionDate { get; set; }
    public string Role { get; set; } = default!;
    public int Energy { get; set; }
    public int EquippedStreakFreezes { get; set; }
    public bool AccountInitialized { get; set; }
    public SubscriptionModel? ActiveSubscription { get; set; }
    public AvatarModel? Avatar { get; set; }
}
