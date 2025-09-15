using AutoMapper;
using Eduriam.Data.Entities;

namespace Eduriam.Application.DTO.Topics
{
    [AutoMap(typeof(Topic))]
    public class TopicBriefDTO : EntityBase
    {
        public string? Name { get; set; }
        public string? ThumbnailUrl { get; set; }
    }
}
