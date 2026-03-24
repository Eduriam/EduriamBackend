using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class UserCourse : EntityBase
{
    public int UserId { get; set; }
    public virtual User User { get; set; } = default!;
    public int CourseId { get; set; }
    public Course Course { get; set; } = default!;
}
