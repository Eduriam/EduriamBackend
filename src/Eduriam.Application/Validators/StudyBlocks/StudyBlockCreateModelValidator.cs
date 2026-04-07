using Eduriam.Application.Models.StudyBlocks;
using FluentValidation;

namespace Eduriam.Application.Validators.StudyBlocks;

public class StudyBlockCreateModelValidator : AbstractValidator<StudyBlockCreateModel>
{
    public StudyBlockCreateModelValidator()
    {
        RuleFor(x => x.Type)
            .NotNull()
            .IsInEnum();

        RuleFor(x => x.Mode)
            .NotNull()
            .IsInEnum();

        RuleFor(x => x.Content).NotNull();

        RuleFor(x => x.AtomId).NotNull();
    }
}

