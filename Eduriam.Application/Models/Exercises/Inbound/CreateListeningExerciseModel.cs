using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.Exercises.Inbound;

public class CreateListeningExerciseModel : CreateExerciseModel
{
    [Required]
    public string AudioUrl { get; set; } = default!;
    [Required]
    public string QuestionL2 { get; set; } = default!;
    [Required]
    public string AnswerL2 { get; set; } = default!;
    public string? ImageUrl { get; set; }
}