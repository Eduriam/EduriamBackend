using Eduriam.Application.Models.Atoms;
using FluentValidation;

namespace Eduriam.Application.Validators.Atoms;

public class AtomAddToLessonModelValidator : AbstractValidator<AtomAddToLessonModel>
{
    public AtomAddToLessonModelValidator()
    {
        RuleFor(x => x.OrderInLesson)
            .GreaterThanOrEqualTo(0)
            .WithMessage("OrderInLesson must be a non-negative number.");
    }
}

