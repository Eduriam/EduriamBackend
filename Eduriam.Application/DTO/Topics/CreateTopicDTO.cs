using AutoMapper;
using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Enums;

namespace Eduriam.Application.DTO.Topics
{
    [AutoMap(typeof(Topic), ReverseMap = true)]
    public class CreateTopicDTO
    {
        public string Name { get; set; }
        public string ThumbnailUrl { get; set; }
        public bool IsFeatured { get; set; }
        public bool IsDefault { get; set; }
        public TopicCategory Category { get; set; }
    }
}
