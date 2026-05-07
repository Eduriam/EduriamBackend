using FluentValidation;
using Eduriam.Data.Entities;
namespace Eduriam.Application.Models.Chapters;

public class ChapterCreateModel
{
    public int CourseId { get; set; }
    public string Name { get; set; } = default!;
    public int? Order { get; set; }
}

internal sealed class ChapterCreateModelValidator : AbstractValidator<ChapterCreateModel>
{
    public ChapterCreateModelValidator()
    {
        RuleFor(x => x.CourseId).NotNull();

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(Chapter.NameMaxLength);

        RuleFor(x => x.Order).NotNull();
    }
}
