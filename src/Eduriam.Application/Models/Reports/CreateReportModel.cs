using FluentValidation;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Reports;

public class CreateReportModel
{
    public ReportType Type { get; set; }
    public ReportProblemType ProblemTypeId { get; set; }
    public string? Description { get; set; }
    public CreateReportContextModel? Context { get; set; }
}

internal sealed class CreateReportModelValidator : AbstractValidator<CreateReportModel>
{
    public CreateReportModelValidator()
    {
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.ProblemTypeId).IsInEnum();
        RuleFor(x => x.Description)
            .MaximumLength(Report.DescriptionMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.Description));

        When(x => x.Type == ReportType.StudyBlock, () =>
        {
            RuleFor(x => x.Context)
                .NotNull()
                .WithMessage("Context is required for study block reports.");

            RuleFor(x => x.Context!.StudyBlockId)
                .NotNull()
                .WithMessage("StudyBlockId is required for study block reports.");
        });

        When(x => x.Context is not null, () =>
        {
            RuleFor(x => x.Context!.Answer)
                .NotEmpty()
                .WithMessage("Answer is required.")
                .MaximumLength(ReportContext.AnswerMaxLength);
        });
    }
}
