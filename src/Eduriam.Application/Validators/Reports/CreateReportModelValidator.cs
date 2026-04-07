using Eduriam.Application.Models.Reports;
using Eduriam.Data.Entities;
using FluentValidation;

namespace Eduriam.Application.Validators.Reports;

public class CreateReportModelValidator : AbstractValidator<CreateReportModel>
{
    public CreateReportModelValidator()
    {
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.ProblemTypeId).IsInEnum();

        When(x => x.Type == Data.Enums.ReportType.StudyBlock, () =>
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

