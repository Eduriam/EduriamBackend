using Eduriam.Data.Entities.Relations;

namespace Eduriam.Data.Entities;

public class Course : EntityBase
{
    public string Language1 { get; set; } = default!;
    public string Language2 { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? ThumbnailUrl { get; set; }
    public virtual List<User> Users { get; set; } = [];
    public virtual List<UserCourse> UserCourses { get; set; } = [];
    public virtual List<Topic> Topics { get; set; } = [];
    public virtual List<Lesson> Lessons { get; set; } = [];
}
