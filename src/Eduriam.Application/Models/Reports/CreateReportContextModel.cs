using System.ComponentModel.DataAnnotations;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Reports;

public class CreateReportContextModel
{
    public int? StudyBlockId { get; set; }

    [Required]
    [MaxLength(ReportContext.AnswerMaxLength)]
    public string Answer { get; set; } = default!;
}

