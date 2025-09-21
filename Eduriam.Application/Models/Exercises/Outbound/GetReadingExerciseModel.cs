namespace Eduriam.Application.Models.Exercises.Outbound;

public class GetReadingExerciseModel : GetExerciseModel
{
    public string Article { get; set; } = default!;
    public string QuestionL2 { get; set; } = default!;
    public string AnswerL2 { get; set; } = default!;
    public string? ImageUrl { get; set; }
}