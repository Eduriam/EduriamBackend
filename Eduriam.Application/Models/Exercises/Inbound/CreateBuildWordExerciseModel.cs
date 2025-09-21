using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.Exercises.Inbound;

public class CreateBuildWordExerciseModel : CreateExerciseModel
{
    [Required]
    public string WordL1 { get; set; } = default!;
    [Required]
    public string WordL2 { get; set; } = default!;
    public string[]? Letters { get; set; }
    public string? ImageUrl { get; set; }
    public string? WordL2AudioUrl { get; set; }
}