using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class LessonAtom : EntityBase
{
    public int? CmsGroupOrder { get; set; }

    public int AtomId { get; set; }
    public virtual Atom Atom { get; set; } = default!;
    public int LessonId { get; set; }
    public virtual Lesson Lesson { get; set; } = default!;
    public int Order { get; set; }
}
