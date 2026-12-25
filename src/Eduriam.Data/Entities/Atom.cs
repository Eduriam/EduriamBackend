using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class Atom : EntityBase
{
    public Guid? CmsCourseId { get; set; }
    public Guid? CmsAtomId { get; set; }

    public const int ObjectiveNameMaxLength = 300;

    public string ObjectiveName { get; set; } = default!;
    public ICollection<LessonAtom> LessonAtoms { get; set; } = [];
    public ICollection<StudyBlock> StudyBlocks { get; set; } = [];
}
