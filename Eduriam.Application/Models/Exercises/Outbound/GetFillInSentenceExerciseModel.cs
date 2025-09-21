namespace Eduriam.Application.Models.Exercises.Outbound;

public class GetFillInSentenceExerciseModel : GetExerciseModel
{
    public string TextL1 { get; set; } = default!;
    public string TextL2 { get; set; } = default!;
    public int[] BlankIndexes { get; set; } = default!;
    public string[] Options { get; set; } = default!;
    public string? ImageUrl { get; set; }
}