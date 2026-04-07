using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class Course : EntityBase
{
    public const int NameMaxLength = 200;
    public const int DescriptionMaxLength = 2000;
    public const int CategoryMaxLength = 200;
    public const int LogoIdMaxLength = 128;
    public const int ShortDescriptionMaxLength = 400;

    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string? ThumbnailUrl { get; set; }
    public string? Category { get; set; }
    public string? LogoId { get; set; }
    public string? ShortDescription { get; set; }
    public bool Premium { get; set; }
    public virtual ICollection<Chapter> Chapters { get; set; } = [];
    public virtual ICollection<UserCourse> UserCourses { get; set; } = [];
    public virtual ICollection<CourseTag> CourseTags { get; set; } = [];
    public virtual ICollection<StudyPathCourse> StudyPathCourses { get; set; } = [];
    public virtual ICollection<CoursePrerequisite> Prerequisites { get; set; } = [];
    public virtual ICollection<CoursePrerequisite> RequiredFor { get; set; } = [];
}
