using AutoMapper;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Users;

[AutoMap(typeof(User))]
public class GetFollowerModel
{
    public string Id { get; set; } = default!;
    public string? Name { get; set; }
    public string? Username { get; set; }
    public bool IsFollowed { get; set; } = false;
}