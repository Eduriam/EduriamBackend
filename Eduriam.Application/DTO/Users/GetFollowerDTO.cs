using AutoMapper;
using Eduriam.Data.Entities;

namespace Eduriam.Application.DTO.Users
{
    [AutoMap(typeof(User))]

    public class GetFollowerDTO
    {
        public string Id { get; set; }
        public string? Name { get; set; }
        public string? Username { get; set; }
        public bool IsFollowed { get; set; } = false;
    }
}
