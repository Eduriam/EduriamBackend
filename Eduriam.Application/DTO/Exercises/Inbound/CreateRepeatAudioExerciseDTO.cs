using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.DTO.Exercises.Inbound
{

    public class CreateRepeatAudioExerciseDTO : CreateExerciseDTO
    {
        [Required]
        public string? TextL2 { get; set; }
        [Required]
        public string? AudioUrl { get; set; }
    }

}
