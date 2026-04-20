using System.Text.Json;
using Eduriam.Data.Enums;
using FluentValidation;

namespace Eduriam.Application.Models.StudyBlocks;

public class StudyBlockCreateModel
{
    public StudyBlockType? Type { get; set; }
    public StudyBlockMode? Mode { get; set; }
    public int? Order { get; set; }
    public JsonElement Content { get; set; }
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

        RuleFor(x => x.Content)
            .Must(content => content.ValueKind is not JsonValueKind.Undefined and not JsonValueKind.Null);

        RuleFor(x => x.AtomId).NotNull();
    }
}
