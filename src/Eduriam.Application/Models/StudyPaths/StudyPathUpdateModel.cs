using FluentValidation;
using Eduriam.Data.Entities;
namespace Eduriam.Application.Models.StudyPaths;

public class StudyPathUpdateModel
{
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string ThumbnailUrl { get; set; } = default!;
    public string? Category { get; set; }
    public string? LogoId { get; set; }
    public string? ShortDescription { get; set; }
    public bool Premium { get; set; }
    public IReadOnlyList<int> CourseIds { get; set; } = [];
}

internal sealed class StudyPathUpdateModelValidator : AbstractValidator<StudyPathUpdateModel>
{
    public StudyPathUpdateModelValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(Product.NameMaxLength);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(Product.DescriptionMaxLength);

        RuleFor(x => x.ThumbnailUrl)
            .NotEmpty()
            .Must(u => Uri.TryCreate(u, UriKind.Absolute, out _));

        RuleFor(x => x.Category)
            .MaximumLength(Product.CategoryMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.Category));

        RuleFor(x => x.LogoId)
            .MaximumLength(Product.LogoIdMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.LogoId));

        RuleFor(x => x.ShortDescription)
            .MaximumLength(Product.ShortDescriptionMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.ShortDescription));

        RuleFor(x => x.CourseIds)
            .NotNull();

        RuleFor(x => x.CourseIds)
            .Must(ids => ids.Distinct().Count() == ids.Count)
            .WithMessage("Duplicate course ids are not allowed.");
    }
}
