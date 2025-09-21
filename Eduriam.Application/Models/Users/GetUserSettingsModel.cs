using AutoMapper;
using AutoMapper.Configuration.Annotations;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Users;

[AutoMap(typeof(User))]
public class GetUserSettingsModel
{
    public string? Name { get; set; }
    public string? Username { get; set; }
    public string? Email { get; set; }
    [SourceMember(nameof(User.DailyGoalMs))]
    public long? DailyGoal { get; set; }
}