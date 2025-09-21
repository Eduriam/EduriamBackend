namespace Eduriam.Application.Models.Exercises.Outbound;

public class GetTextExerciseModel : GetExerciseModel
{
    public string TextL1 { get; set; } = default!;
    public string TextL2 { get; set; } = default!;
    public string? Explanation { get; set; }
    public string? ImageUrl { get; set; }
    public string? TextL2AudioUrl { get; set; }
}