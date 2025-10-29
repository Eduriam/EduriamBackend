using Eduriam.Data.Data;
using Eduriam.Data.Enums;

namespace Eduriam.Data.Entities;

public class Atom : EntityBase
{
    public string ObjectiveName { get; set; } = default!;
    public ICollection<LessonAtoms> LessonAtoms { get; set; } = [];
}
