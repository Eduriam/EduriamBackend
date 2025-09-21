using Eduriam.Data.Entities.Enums;
using Eduriam.Data.Entities.Relations;
using System.ComponentModel.DataAnnotations;

namespace Eduriam.Data.Entities;

public class Topic : EntityBase
{
    [Required]
    public string? Name { get; set; }
    public string? ThumbnailUrl { get; set; }
    [Required]
    public bool IsDefault { get; set; } = true;
    [Required]
    public bool IsFeatured { get; set; } = true;
    public TopicCategory? Category { get; set; }
    public int LessonsTotal { get; set; } = 0;
    public List<User> Users { get; set; } = new();
    public List<UserTopic> UserTopics { get; set; } = new();
    public List<Lesson> Lessons { get; set; } = new();
    public List<TopicLesson> TopicLessons { get; set; } = new();
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
}
