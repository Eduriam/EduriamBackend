namespace Eduriam.Application.Models.Exercises.Outbound;

public class GetShortListeningExerciseModel : GetExerciseModel
{
    public string TextL2 { get; set; } = default!;
    public string TextL2AudioUrl { get; set; } = default!;
}