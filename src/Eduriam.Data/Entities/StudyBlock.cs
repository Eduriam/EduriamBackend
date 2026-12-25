using System.Text.Json;
using Eduriam.Data.Entities.Base;
using Eduriam.Data.Enums;

namespace Eduriam.Data.Entities;

public class StudyBlock : EntityBase
{
    public string? CmsKey { get; set; }
    public bool CmsArchived { get; set; }

    public StudyBlockType Type { get; set; }
    public StudyBlockMode Mode { get; set; }
    public int? Order { get; set; }
    public JsonDocument Content { get; set; } = default!;
    public int AtomId { get; set; }
    public virtual Atom Atom { get; set; } = default!;
}
