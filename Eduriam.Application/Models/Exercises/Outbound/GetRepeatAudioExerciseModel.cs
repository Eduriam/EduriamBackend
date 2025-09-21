namespace Eduriam.Application.Models.Exercises.Outbound;

public class GetRepeatAudioExerciseModel : GetExerciseModel
{
    public string TextL2 { get; set; } = default!;
    public string AudioUrl { get; set; } = default!;
}