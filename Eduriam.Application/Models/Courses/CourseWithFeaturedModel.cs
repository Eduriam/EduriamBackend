using AutoMapper;
using AutoMapper.Configuration.Annotations;
using Eduriam.Application.Models.Topics;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Courses;

[AutoMap(typeof(Course))]
public class CourseWithFeaturedModel : EntityBase
{
    public string? Language1 { get; set; }
    public string? Language2 { get; set; }
    public string? Name { get; set; }
    public string? ThumbnailUrl { get; set; }
    [SourceMember(nameof(Course.Topics))]
    public List<TopicBriefModel>? FeaturedTopics { get; set; }
}