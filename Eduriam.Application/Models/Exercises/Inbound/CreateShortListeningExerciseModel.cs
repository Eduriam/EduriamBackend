using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.Exercises.Inbound;

public class CreateShortListeningExerciseModel : CreateExerciseModel
{
    [Required]
    public string TextL2 { get; set; } = default!;
    [Required]
    public string TextL2AudioUrl { get; set; } = default!;
}