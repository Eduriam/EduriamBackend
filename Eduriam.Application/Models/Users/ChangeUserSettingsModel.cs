namespace Eduriam.Application.Models.Users;

public class ChangeUserSettingsModel
{
    public string? Name { get; set; }
    public string? Username { get; set; }
    public long? DailyGoal { get; set; }
}