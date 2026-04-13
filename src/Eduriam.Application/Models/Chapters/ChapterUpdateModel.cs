using FluentValidation;
using Eduriam.Data.Entities;
namespace Eduriam.Application.Models.Chapters;

public class ChapterUpdateModel
{
    public string Name { get; set; } = default!;

    public int? Order { get; set; }
}

internal sealed class ChapterUpdateModelValidator : AbstractValidator<ChapterUpdateModel>
{
    public ChapterUpdateModelValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(Chapter.NameMaxLength);

        RuleFor(x => x.Order).NotNull();
    }
}
