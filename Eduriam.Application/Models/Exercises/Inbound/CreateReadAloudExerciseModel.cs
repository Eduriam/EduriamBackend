using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.Exercises.Inbound;

public class CreateReadAloudExerciseModel : CreateExerciseModel
{
    [Required]
    public string TextL2 { get; set; } = default!;
    public string? ImageUrl { get; set; }
}