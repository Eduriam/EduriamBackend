namespace Eduriam.Data.Entities.Exercises;

public class ListeningExercise : Exercise
{
    public string AudioUrl { get; set; } = default!;
    public string QuestionL2 { get; set; } = default!;
    public string AnswerL2 { get; set; } = default!;
    public string? ImageUrl { get; set; }
}
