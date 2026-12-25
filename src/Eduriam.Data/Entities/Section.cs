using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class Section : EntityBase
{
    public int? CmsId { get; set; }
    public bool CmsArchived { get; set; }

    public const int NameMaxLength = 200;

    public string Name { get; set; } = default!;
    public int Order { get; set; }
    public int ChapterId { get; set; }
    public virtual Chapter Chapter { get; set; } = default!;
    public virtual ICollection<Lesson> Lessons { get; set; } = [];
}
