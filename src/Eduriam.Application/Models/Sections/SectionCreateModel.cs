using FluentValidation;
using Eduriam.Data.Entities;
namespace Eduriam.Application.Models.Sections;

public class SectionCreateModel
{
    public int ChapterId { get; set; }
    public string Name { get; set; } = default!;
    public int? Order { get; set; }
}

internal sealed class SectionCreateModelValidator : AbstractValidator<SectionCreateModel>
{
    public SectionCreateModelValidator()
    {
        RuleFor(x => x.ChapterId).NotNull();

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(Section.NameMaxLength);

        RuleFor(x => x.Order).NotNull();
    }
}
