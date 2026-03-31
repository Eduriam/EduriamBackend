using System.ComponentModel.DataAnnotations;
using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Reports;

public class CreateReportModel
{
    [Required]
    public ReportType Type { get; set; }

    [Required]
    public ReportProblemType ProblemTypeId { get; set; }

    public CreateReportContextModel? Context { get; set; }
}

