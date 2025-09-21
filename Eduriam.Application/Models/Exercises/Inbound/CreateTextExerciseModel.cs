using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.Exercises.Inbound;

public class CreateTextExerciseModel : CreateExerciseModel
{
    [Required]
    public string TextL1 { get; set; } = default!;
    [Required]
    public string TextL2 { get; set; } = default!;
    public string? Explanation { get; set; }
    public string? ImageUrl { get; set; }
    public string? TextL2AudioUrl { get; set; }
}