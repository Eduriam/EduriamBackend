using AutoMapper;
using Eduriam.Data.Entities;

namespace Eduriam.Application.DTO.Topics
{
    [AutoMap(typeof(Topic))]

    public class TopicRespDTO
    {
        public long Id {  get; set; }
        public string? Name { get; set; }
        public string? ThumbnailUrl { get; set; }
        public bool Enabled { get; set; } = false;
    }
}
