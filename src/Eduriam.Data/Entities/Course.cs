using System.Text.Json.Serialization;
using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class Course : EntityBase
{
    public int ProductId { get; set; }

    public virtual Product Product { get; set; } = default!;
    public virtual ICollection<Chapter> Chapters { get; set; } = [];
    public virtual ICollection<UserProduct> UserProducts { get; set; } = [];
    public virtual ICollection<CourseTag> CourseTags { get; set; } = [];
    public virtual ICollection<StudyPathCourse> StudyPathCourses { get; set; } = [];
    public virtual ICollection<CoursePrerequisite> Prerequisites { get; set; } = [];
    public virtual ICollection<CoursePrerequisite> RequiredFor { get; set; } = [];
}
