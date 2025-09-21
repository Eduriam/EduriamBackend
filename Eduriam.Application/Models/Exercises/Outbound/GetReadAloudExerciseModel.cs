namespace Eduriam.Application.Models.Exercises.Outbound;

public class GetReadAloudExerciseModel : GetExerciseModel
{
    public string TextL2 { get; set; } = default!;
    public string? ImageUrl { get; set; }
}