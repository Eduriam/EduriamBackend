namespace Eduriam.Data.Entities;
public class CourseLevel : EntityBase
{
    public string Name { get; set; } = default!;
    public int Order { get; set; }
    public int CourseId { get; set; }
    public virtual Course Course { get; set; } = default!;
}
