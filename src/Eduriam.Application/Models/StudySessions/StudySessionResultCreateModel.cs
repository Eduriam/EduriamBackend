using FluentValidation;
namespace Eduriam.Application.Models.StudySessions;

public class StudySessionResultCreateModel
{
    public List<AtomProgressCreateModel> AtomProgress { get; set; } = [];
}

internal sealed class StudySessionResultCreateModelValidator : AbstractValidator<StudySessionResultCreateModel>
{
    public StudySessionResultCreateModelValidator(IValidator<AtomProgressCreateModel> atomProgressValidator)
    {
        RuleFor(x => x.AtomProgress).NotEmpty();
        RuleForEach(x => x.AtomProgress).SetValidator(atomProgressValidator);
    }
}
