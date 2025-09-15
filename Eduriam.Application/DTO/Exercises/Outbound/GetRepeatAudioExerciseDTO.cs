namespace Eduriam.Application.DTO.Exercises.Outbound
{
    public class GetRepeatAudioExerciseDTO : GetExerciseDTO
    {
        public string? TextL2 { get; set; }
        public string? AudioUrl { get; set; }
    }

}
