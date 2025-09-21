using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.Exercises.Inbound;

public class CreateSpeechExerciseModel : CreateExerciseModel
{
    [Required]
    public string AssignmentTopicL2 { get; set; } = default!;
    [Required]
    public int TimeMs { get; set; }
    public string[] Questions { get; set; } = default!;
}