namespace Eduriam.Application.DTO.Exercises.Outbound
{
    public class GetFillInSentenceExerciseDTO : GetExerciseDTO
    {
        public string? TextL1 { get; set; }
        public string? TextL2 { get; set; }
        public int[] BlankIndexes { get; set; }
        public string[] Options { get; set; }
        public string? ImageUrl { get; set; }
    }

}
