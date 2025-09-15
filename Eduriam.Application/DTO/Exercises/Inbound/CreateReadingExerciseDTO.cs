using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.DTO.Exercises.Inbound
{

    public class CreateReadingExerciseDTO : CreateExerciseDTO
    {
        [Required]
        public string? Article { get; set; }
        [Required]
        public string? QuestionL2 { get; set; }
        [Required]
        public string? AnswerL2 { get; set; }
        public string? ImageUrl { get; set; }
    }

}
