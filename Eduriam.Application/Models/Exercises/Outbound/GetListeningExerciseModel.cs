namespace Eduriam.Application.Models.Exercises.Outbound;

public class GetListeningExerciseModel : GetExerciseModel
{
    public string AudioUrl { get; set; } = default!;
    public string QuestionL2 { get; set; } = default!;
    public string AnswerL2 { get; set; } = default!;
    public string? ImageUrl { get; set; }
}