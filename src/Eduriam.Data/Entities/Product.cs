using Eduriam.Data.Entities.Base;
using Eduriam.Data.Enums;

namespace Eduriam.Data.Entities;

public class Product : EntityBase
{
    public Guid? CmsCourseId { get; set; }
    public long? CmsRevision { get; set; }

    public const int NameMaxLength = 200;
    public const int DescriptionMaxLength = 2000;
    public const int CategoryMaxLength = 200;
    public const int LogoIdMaxLength = 128;
    public const int ShortDescriptionMaxLength = 400;

    public ProductType Type { get; set; }
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string ThumbnailUrl { get; set; } = default!;
    public string? Category { get; set; }
    public string LogoId { get; set; } = default!;
    public string? ShortDescription { get; set; }
    public bool Premium { get; set; }

    public virtual ICollection<Chapter> Chapters { get; set; } = [];
    public virtual ICollection<ProductTag> ProductTags { get; set; } = [];
    public virtual ICollection<StudyPathProduct> PathItems { get; set; } = [];
    public virtual ICollection<StudyPathProduct> PathMemberships { get; set; } = [];
    public virtual ICollection<ProductPrerequisite> Prerequisites { get; set; } = [];
    public virtual ICollection<ProductPrerequisite> RequiredFor { get; set; } = [];
    public virtual ICollection<UserProduct> UserProducts { get; set; } = [];
}
