using AutoMapper;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Users;

public class GetFollowerModel
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Username { get; set; }
    public bool IsFollowed { get; set; }
}