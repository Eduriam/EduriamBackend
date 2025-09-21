using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.Exercises.Inbound;

public class CreateFillInSentenceExerciseModel : CreateExerciseModel
{
    [Required]
    public string TextL1 { get; set; } = default!;
    [Required]
    public string TextL2 { get; set; } = default!;
    public int[]? BlankIndexes { get; set; }
    public string[]? Options { get; set; }
    public string? ImageUrl { get; set; }
}