using AutoMapper;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Topics;

[AutoMap(typeof(Topic))]
public class TopicBriefModel : EntityBase
{
    public string? Name { get; set; }
    public string? ThumbnailUrl { get; set; }
}