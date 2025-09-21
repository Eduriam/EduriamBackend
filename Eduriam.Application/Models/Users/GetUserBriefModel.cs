using AutoMapper;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Users;

[AutoMap(typeof(User))]
public class GetUserBriefModel
{
    public string Id { get; set; } = default!;
    public string? Username { get; set; }
    public string? Name { get; set; }
    public string? ProfileImageUrl { get; set; }
    public bool IsFollowed { get; set; } = false;
}