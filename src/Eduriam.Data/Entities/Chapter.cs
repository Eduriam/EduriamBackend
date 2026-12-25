using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class Chapter : EntityBase
{
    public int? CmsId { get; set; }
    public bool CmsArchived { get; set; }

    public const int NameMaxLength = 200;

    public string Name { get; set; } = default!;
    public int Order { get; set; }
    public int CourseId { get; set; }
    public virtual Product Product { get; set; } = default!;
    public virtual ICollection<Section> Sections { get; set; } = [];
}
