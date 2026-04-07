using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Reports;

public class CreateReportContextModel
{
    public int? StudyBlockId { get; set; }

    public string Answer { get; set; } = default!;
}

