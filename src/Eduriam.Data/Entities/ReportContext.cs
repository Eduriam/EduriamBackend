using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class ReportContext : EntityBase
{
    public const int AnswerMaxLength = 1000;

    public int ReportId { get; set; }
    public virtual Report Report { get; set; } = default!;

    public int? StudyBlockId { get; set; }
    public virtual StudyBlock? StudyBlock { get; set; }

    public string Answer { get; set; } = default!;
}

