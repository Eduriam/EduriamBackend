using Eduriam.Data.Entities.Enums;
using Eduriam.Data.Entities.Relations;

namespace Eduriam.Data.Entities;

public class Lesson : EntityBase
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public LessonType? Type { get; set; }
    public LessonLevel? Level { get; set; }
    public string? BackgroundImageUrl {  get; set; }
    public string? VideoId { get; set; }
    public string? Icon { get; set; }
    public double? OrderOnMap {  get; set; }
    public bool IsCustom { get; set; }
    public int ItemsTotal { get; set; }
    public virtual List<User> Users { get; set; } = new();
    public virtual List<UserLesson> UserLessons { get; set; } = new();
    public virtual List<Topic> Topics { get; set; } = new();
    public virtual List<TopicLesson> TopicLessons { get; set; } = new();
    public virtual List<LessonItem> LessonItems { get; set; } = new();
    public virtual List<LessonItemLesson> LessonItemLessons { get; set; } = new();
    public int? CourseId { get; set; }
    public virtual Course? Course { get; set; }
    public int? AuthorId { get; set; }
    public virtual User? Author { get; set; }

}
