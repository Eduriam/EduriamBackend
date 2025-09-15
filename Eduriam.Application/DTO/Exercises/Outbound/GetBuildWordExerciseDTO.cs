namespace Eduriam.Application.DTO.Exercises.Outbound
{
    public class GetBuildWordExerciseDTO : GetExerciseDTO
    {
        public string? WordL1 { get; set; }
        public string? WordL2 { get; set; }
        public string[] Letters { get; set; }
        public string? ImageUrl { get; set; }
        public string? WordL2AudioUrl { get; set; }
    }

}
