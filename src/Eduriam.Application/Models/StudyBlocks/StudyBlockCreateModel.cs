using FluentValidation;
using System.Text.Json;
using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.StudyBlocks;

public class StudyBlockCreateModel
{
    public StudyBlockType? Type { get; set; }
    public StudyBlockMode? Mode { get; set; }
    public int? Order { get; set; }
    public JsonDocument Content { get; set; } = default!;
    public int AtomId { get; set; }
}

internal sealed class StudyBlockCreateModelValidator : AbstractValidator<StudyBlockCreateModel>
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
