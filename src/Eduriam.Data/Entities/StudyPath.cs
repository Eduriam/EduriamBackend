using System.Text.Json.Serialization;
using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class StudyPath : EntityBase
{
    public int ProductId { get; set; }

    public virtual Product Product { get; set; } = default!;

    public virtual ICollection<StudyPathCourse> StudyPathCourses { get; set; } = [];
    public virtual ICollection<UserProduct> UserProducts { get; set; } = [];
}
