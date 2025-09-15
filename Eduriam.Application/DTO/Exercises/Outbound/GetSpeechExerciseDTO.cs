namespace Eduriam.Application.DTO.Exercises.Outbound
{
    public class GetSpeechExerciseDTO : GetExerciseDTO
    {
        public string? AssignmentTopicL2 { get; set; }
        public int TimeMs { get; set; }
        public string[] Questions { get; set; }
    }

}
