using System.ComponentModel.DataAnnotations;

namespace Eduriam.Data.Entities.Exercises;

public class ReadingExercise : Exercise
{
    public string? Article { get; set; } = default!;
    public string? QuestionL2 { get; set; } = default!;
    public string? AnswerL2 { get; set; } = default!;
    public string? ImageUrl { get; set; }
}
