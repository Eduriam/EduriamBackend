namespace Eduriam.Application.DTO.Exercises.Outbound
{
    public class GetReadingExerciseDTO : GetExerciseDTO
    {
        public string? Article { get; set; }
        public string? QuestionL2 { get; set; }
        public string? AnswerL2 { get; set; }
        public string? ImageUrl { get; set; }
    }

}
