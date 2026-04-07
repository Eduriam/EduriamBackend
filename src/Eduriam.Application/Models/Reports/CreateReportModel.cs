using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Reports;

public class CreateReportModel
{
    public ReportType Type { get; set; }

    public ReportProblemType ProblemTypeId { get; set; }

    public CreateReportContextModel? Context { get; set; }
}

