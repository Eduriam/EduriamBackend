namespace Eduriam.Data.Entities;

public class Course : EntityBase
{
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string? ThumbnailUrl { get; set; }
    public virtual ICollection<UserCourse> UserCourses { get; set; } = [];
    public virtual ICollection<CourseLevel> CourseLevels { get; set; } = [];
    public virtual ICollection<Lesson> Lessons { get; set; } = [];
}
