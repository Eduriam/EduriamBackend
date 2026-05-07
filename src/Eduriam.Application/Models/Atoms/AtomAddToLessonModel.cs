using FluentValidation;
namespace Eduriam.Application.Models.Atoms;

public class AtomAddToLessonModel
{
    public int OrderInLesson { get; set; }
}

internal sealed class AtomAddToLessonModelValidator : AbstractValidator<AtomAddToLessonModel>
{
    public AtomAddToLessonModelValidator()
    {
        RuleFor(x => x.OrderInLesson)
            .GreaterThanOrEqualTo(0)
            .WithMessage("OrderInLesson must be a non-negative number.");
    }
}
