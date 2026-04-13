using FluentValidation;
using Eduriam.Data.Entities;
namespace Eduriam.Application.Models.Courses;

public class CourseCreateModel
{
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string ThumbnailUrl { get; set; } = default!;
    public string? Category { get; set; }
    public string? LogoId { get; set; }
    public string? ShortDescription { get; set; }
    public bool Premium { get; set; }
    public IReadOnlyList<int> PrerequisiteCourseIds { get; set; } = [];
    public List<ProductTagInputModel>? Tags { get; set; }
}

internal sealed class CourseCreateModelValidator : AbstractValidator<CourseCreateModel>
{
    public CourseCreateModelValidator(IValidator<ProductTagInputModel> tagValidator)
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

        RuleFor(x => x.PrerequisiteCourseIds)
            .NotNull();

        RuleFor(x => x.PrerequisiteCourseIds)
            .Must(ids => ids.Distinct().Count() == ids.Count)
            .WithMessage("Duplicate prerequisite course ids are not allowed.");

        RuleFor(x => x.PrerequisiteCourseIds)
            .Must(ids => ids.All(id => id > 0))
            .When(x => x.PrerequisiteCourseIds is { Count: > 0 })
            .WithMessage("Prerequisite course ids must be positive.");

        When(x => x.Tags is { Count: > 0 }, () =>
        {
            RuleForEach(x => x.Tags!).SetValidator(tagValidator);
        });

        RuleFor(x => x.Tags!)
            .Must(tags => tags.Select(t => (t.Dimension, t.Value)).Distinct().Count() == tags.Count)
            .When(x => x.Tags is { Count: > 0 })
            .WithMessage("Duplicate course tags are not allowed.");
    }
}
