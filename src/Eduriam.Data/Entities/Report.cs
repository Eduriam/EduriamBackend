using Eduriam.Data.Entities.Base;
using Eduriam.Data.Enums;

namespace Eduriam.Data.Entities;

public class Report : EntityBase
{
    public const int DescriptionMaxLength = 2000;

    public int UserId { get; set; }
    public virtual User User { get; set; } = default!;

    public ReportType Type { get; set; }
    public ReportProblemType ProblemTypeId { get; set; }
    public string? Description { get; set; }
    public int? ContextId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ReportContext? Context { get; set; }
}

