using Eduriam.Data.Entities.Enums;
using Eduriam.Data.Entities.Relations;

namespace Eduriam.Data.Entities;

public class Topic : EntityBase
{
    public string Name { get; set; } = default!;
    public string? ThumbnailUrl { get; set; }
    public bool IsDefault { get; set; } = true;
    public bool IsFeatured { get; set; } = true;
    public TopicCategory? Category { get; set; }
    public int LessonsTotal { get; set; } = 0;
    public List<User> Users { get; set; } = [];
    public List<UserTopic> UserTopics { get; set; } = [];
    public List<Lesson> Lessons { get; set; } = [];
    public List<TopicLesson> TopicLessons { get; set; } = [];
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
}
