using Eduriam.Data.Entities.Relations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Eduriam.Data.Entities;

[Table("Course")]
public class Course : EntityBase
{
    public string Language1 { get; set; } = default!;
    public string Language2 { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? ThumbnailUrl { get; set; }
    public virtual List<User> Users { get; set; } = new();
    public virtual List<UserCourse> UserCourses { get; set; } = new();
    public virtual List<Topic> Topics { get; set; } = new();
    public virtual List<Lesson> Lessons { get; set; } = new();
}
