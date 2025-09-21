namespace Eduriam.Application.Models.Exercises.Outbound;

public class GetSpeechExerciseModel : GetExerciseModel
{
    public string AssignmentTopicL2 { get; set; } = default!;
    public int TimeMs { get; set; }
    public string[] Questions { get; set; } = default!;
}