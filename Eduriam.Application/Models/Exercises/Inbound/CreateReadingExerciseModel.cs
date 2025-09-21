using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.Exercises.Inbound;

public class CreateReadingExerciseModel : CreateExerciseModel
{
    [Required]
    public string Article { get; set; } = default!;
    [Required]
    public string QuestionL2 { get; set; } = default!;
    [Required]
    public string AnswerL2 { get; set; } = default!;
    public string? ImageUrl { get; set; }
}