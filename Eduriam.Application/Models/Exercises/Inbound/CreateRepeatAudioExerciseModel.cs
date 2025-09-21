using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.Exercises.Inbound;

public class CreateRepeatAudioExerciseModel : CreateExerciseModel
{
    [Required]
    public string TextL2 { get; set; } = default!;
    [Required]
    public string AudioUrl { get; set; } = default!;
}