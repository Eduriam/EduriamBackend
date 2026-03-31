using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class Certificate : EntityBase
{
    public int UserId { get; set; }
    public virtual User User { get; set; } = default!;

    public int UserCourseId { get; set; }
    public virtual UserCourse UserCourse { get; set; } = default!;

    public DateTime CreatedAt { get; set; }
}

