using AutoMapper;
using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Enums;

namespace Eduriam.Application.Models.Topics;

[AutoMap(typeof(Topic), ReverseMap = true)]
public class CreateTopicModel
{
    public string Name { get; set; } = default!;
    public string ThumbnailUrl { get; set; } = default!;
    public bool IsFeatured { get; set; }
    public bool IsDefault { get; set; }
    public TopicCategory Category { get; set; }
}