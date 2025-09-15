using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.DTO.Exercises.Inbound
{
    public class CreateSpeechExerciseDTO : CreateExerciseDTO
    {
        [Required]
        public string? AssignmentTopicL2 { get; set; }
        [Required]
        public int TimeMs { get; set; }
        public string[] Questions { get; set; }
    }

}
