using Eduriam.Application.Models.StudySessions;
using FluentValidation;

namespace Eduriam.Application.Validators.StudySessions;

public class StudySessionResultCreateModelValidator : AbstractValidator<StudySessionResultCreateModel>
{
    public StudySessionResultCreateModelValidator(IValidator<AtomProgressCreateModel> atomProgressValidator)
    {
        RuleFor(x => x.AtomProgress).NotEmpty();
        RuleForEach(x => x.AtomProgress).SetValidator(atomProgressValidator);
    }
}

