namespace Eduriam.Application.DTO.Exercises.Outbound
{
    public class GetTextExerciseDTO : GetExerciseDTO
    {
        public string? TextL1 { get; set; }
        public string? TextL2 { get; set; }
        public string? Explanation { get; set; }
        public string? ImageUrl { get; set; }
        public string? TextL2AudioUrl { get; set; }
    }

}
